using System;
using Disruptura.Constants;
using Disruptura.Constants.Effect;
using Disruptura.Models.Interfaces;

namespace Disruptura.Models {

    internal class Effect<TargetType> : IIdentity, IEffect
         where TargetType : Enum {

        /*  ======   /
        /   Fields   /
        /   ======  */

        private readonly float totalMinutes;
        private readonly EffectType type;

        private float minutesDuration = 0;

        /*  ==================   /
        /   Private Properties   /
        /   ==================  */

        private EffectType Type { get; }

        /*  =================   /
        /   Public Properties   /
        /   =================  */

        public bool IsExpired {
            get { return !IsPermanent && ActivationDelay <= 0 && Duration <= 0; }
        }
        public bool IsActive {
            get { return ActivationDelay <= 0 && (Duration > 0 || IsPermanent); }
        }
        public bool IsPermanent { get; }
        public TargetType Target { get; }
        public float ActivationDelay { get; private set; }
        public int ActivationDelayInTurns {
            get {
                return (int)Math.Ceiling(
                    ActivationDelay /
                    TimeStandard.TurnInMinutes
                );
            }
        }
        public float Duration {
            get { return minutesDuration; }
            private set {
                value = Math.Max(0, value);
                minutesDuration = value;
            }
        }
        public string Name { get; }
        public string Description { get; }
        public IIdentity Source { get; }
        public (float Value, float Percentage) BaseTurnValues { get; }
        public (float Value, float Percentage) TurnValueModifier {
            get {
                return GetValueModifier(Duration);
            }
        }
        public string? Id { get; }

        /*  ===========   /
        /   Constructor   /
        /   ===========  */

        public Effect(
            string name,
            string description,
            IIdentity source,
            EffectType type,
            TargetType target,
            float duration,
            (float Value, float Percentage) baseTurnValues,
            float activationDelay,
            bool isPermanent = false,
            float? totalMinutes = null,
            string? id = null
        ) {

            Name = name;
            Description = description;
            Source = source;
            Id = id;

            BaseTurnValues = (
                    baseTurnValues.Value,
                    Math.Max(0, baseTurnValues.Percentage)
                );

            if (isPermanent)
                this.type = EffectType.Fixed;
            else
                this.type = type;

            Target = target;
            IsPermanent = isPermanent;

            Duration = isPermanent ? 0f : duration;

            this.totalMinutes =
                Math.Max(1f, totalMinutes ?? Duration);

            ActivationDelay = activationDelay;
        }

        /*  ==============   /
        /   Public Methods   /
        /   ==============  */

        public void PassTime(float minutes) {

            if (ActivationDelay > 0) {

                float consumedDelay =
                    Math.Min(ActivationDelay, minutes);

                ActivationDelay -= consumedDelay;
                minutes -= consumedDelay;
            }

            if (minutes <= 0)
                return;

            if (!IsActive)
                return;

            if (!IsPermanent)
                Duration -= minutes;
        }

        public (float Value, float Percentage) Simulate(float minutesToPass) {
            float accumulatedValue = 0;
            float accumulatedPercentage = 1;

            float currentDuration = Duration;
            float delay = ActivationDelay;

            if (delay > 0) {
                float toConsume = Math.Min(delay, minutesToPass);
                delay -= toConsume;
                minutesToPass -= toConsume;
            }   //Minutes agr 

            if (minutesToPass <= 0)
                return (0, 1);

            if (delay > 0 || (!IsPermanent && currentDuration <= 0))
                return (0, 1);

            minutesToPass = IsPermanent
                ? minutesToPass
                : Math.Min(minutesToPass, currentDuration);

            (float Value, float Percentage) valueModifier;
            float step;

            while (minutesToPass > 0) {

                step = Math.Min(TimeStandard.TurnInMinutes, minutesToPass);

                valueModifier = GetValueModifier(currentDuration);

                accumulatedValue += valueModifier.Value * (step / TimeStandard.TurnInMinutes);
                accumulatedPercentage *= MathF.Pow(valueModifier.Percentage, step / TimeStandard.TurnInMinutes);

                if (!IsPermanent)
                    currentDuration -= step;

                minutesToPass -= step;
            }

            return (accumulatedValue, accumulatedPercentage);
        }


        /*  ===============   /
        /   Private Methods   /
        /   ===============  */

        private float BellCurve(float currentMinutes) {

            float offset =
                Type == EffectType.Slow
                    ? EffectStandard.slowBellOffSet
                    : EffectStandard.fastBellOffSet;

            return MathF.Exp(
                -MathF.Pow(
                    (
                        currentMinutes /
                        totalMinutes - offset
                    ) *
                    EffectStandard.bellIntensity,
                    2
                )
            );
        }

        private (float Value, float Percentage) GetValueModifier(float currentMinutesDuration) {
            if (IsPermanent)
                return BaseTurnValues;
            switch (Type) {

                case EffectType.Slow: {
                    float bell = BellCurve(totalMinutes - currentMinutesDuration);

                    float v = (
                            EffectStandard.minPoisonValuePercentage * BaseTurnValues.Value +
                            (1.0f - EffectStandard.minPoisonValuePercentage) *
                            BaseTurnValues.Value *
                            bell
                        ) *
                        EffectStandard.slowPoisonMult;

                    float p = (
                            EffectStandard.minPoisonValuePercentage * BaseTurnValues.Percentage +
                            (1.0f - EffectStandard.minPoisonValuePercentage) *
                            BaseTurnValues.Percentage *
                            bell
                        ) *
                        EffectStandard.slowPoisonMult;

                    return (v, p);
                }

                case EffectType.Fast: {

                        float bell = BellCurve(totalMinutes - currentMinutesDuration);

                        float v = (
                                EffectStandard.minPoisonValuePercentage * BaseTurnValues.Value +
                                (1.0f - EffectStandard.minPoisonValuePercentage) *
                                BaseTurnValues.Value *
                                bell
                            ) *
                            EffectStandard.fastPoisonMult;

                        float p = (
                                EffectStandard.minPoisonValuePercentage * BaseTurnValues.Percentage +
                                (1.0f - EffectStandard.minPoisonValuePercentage) *
                                BaseTurnValues.Percentage *
                                bell
                            ) *
                            EffectStandard.fastPoisonMult;

                        return (v, p);
                    }

                case EffectType.Fixed: {
                        return (BaseTurnValues.Value, BaseTurnValues.Percentage);
                    }

                default:
                    return (0f, 1f);
            }
        }

    }
}