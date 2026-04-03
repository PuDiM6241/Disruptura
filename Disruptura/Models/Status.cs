using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using Disruptura.Constants;
using Disruptura.Constants.Effect;
using Disruptura.Models.Abstracts;
using Disruptura.Models.Interfaces;

namespace Disruptura.Models {

    public enum StatsEffectTargets {
        Value,
        HourlyChangeRateValue,
        HourlyChangeRatePercentage,
        CurrentValue
    }

    internal class Status : Effectable<StatsEffectTargets> {

        /*  ======   /
        /   Fields   / 
        /   ======  */

        public readonly StatsConfig Cfg;
        public readonly Character Owner;
        public readonly float baseHourlyChangeRateValue;
        public readonly float baseHourlyChangeRatePercentage;

        private float currentValue;
        private int baseValue;

        /*  ==================   /
        /   Private Properties   /
        /   ==================  */

        /*  =================   /
        /   Public Properties   /
        /   =================  */

        public Stats Name { get; set; }
        public float CurrentValue {
            get { return currentValue; }
            set {
                int oldValue = (int)currentValue;
                currentValue = Cfg.fCurrentValueSet(value, this);
                CurrentValueChanged?.Invoke(oldValue, this);
            }
        }

        public int BaseValue {
            get { return baseValue; }
            set {
                int oldValue = baseValue;
                baseValue = value;
                BaseValueChanged?.Invoke(oldValue, this);
            }
        }

        public float Value {
            get {
                if ( IsValueDirty[StatsEffectTargets.Value] ) {
                    float oldValue = ValuesCache[StatsEffectTargets.Value];
                    ValuesCache[StatsEffectTargets.Value] = fApplyEffects(
                        Cfg.fGetValue(null, this), //Isso aqui é geralmente funcao de Scale usando o AttributeRef
                        Effects[StatsEffectTargets.Value]?.Where(e => e.IsActive) ?? []
                    );
                    IsValueDirty[StatsEffectTargets.Value] = false;
                    ValueChanged?.Invoke(oldValue, this);
                }
                return ValuesCache[StatsEffectTargets.Value];
            }
        }

        public float HourlyChangeRateValue {
            get {
                if ( IsValueDirty[StatsEffectTargets.HourlyChangeRateValue] ) {
                    float oldValue = ValuesCache[StatsEffectTargets.HourlyChangeRateValue];
                    ValuesCache[StatsEffectTargets.HourlyChangeRateValue] = fApplyEffects(
                        Cfg.fGetChangeRateValue(null, this), //Isso aqui é geralmente funcao de Scale usando o AttributeRef
                        Effects[StatsEffectTargets.HourlyChangeRateValue]?.Where(e => e.IsActive).ToList() ?? []
                    );
                    IsValueDirty[StatsEffectTargets.HourlyChangeRateValue] = false;
                    ValueChanged?.Invoke(oldValue, this);
                }
                return ValuesCache[StatsEffectTargets.HourlyChangeRateValue];
            }
        }

        public float HourlyChangeRatePercentage {
            get {
                if ( IsValueDirty[StatsEffectTargets.HourlyChangeRatePercentage] ) {
                    float oldValue = ValuesCache[StatsEffectTargets.HourlyChangeRatePercentage];
                    ValuesCache[StatsEffectTargets.HourlyChangeRatePercentage] = fApplyEffects(
                        Cfg.fGetChangeRatePercentage(null, this), //Isso aqui é geralmente funcao de Scale usando o AttributeRef
                        Effects[StatsEffectTargets.HourlyChangeRatePercentage]?.Where(e => e.IsActive).ToList() ?? []
                    );
                    IsValueDirty[StatsEffectTargets.HourlyChangeRatePercentage] = false;
                    ValueChanged?.Invoke(oldValue, this);
                }
                return ValuesCache[StatsEffectTargets.HourlyChangeRatePercentage];
            }
        }

        public float TurnConsumption {
            get {
                return (HourlyChangeRateValue + (HourlyChangeRatePercentage * Value)) * TimeStandard.TurnInMinutes / TimeStandard.MinutesInHour;
            }
        }

        /* ======  /
        /  Events  /
        /  ====== */

        public event Action<float, Status>? CurrentValueChanged;
        public event Action<float, Status>? BaseValueChanged;
        public event Action<float, Status>? ValueChanged;
        public event Action<float, Status>? HourlyChangeRateValueChanged;
        public event Action<float, Status>? HourlyChangeRatePercentageChanged;
        public event Action<float, Status>? TimePassed;

        /*  ===========   /
        /   Constructor   /
        /   ===========  */

        public Status(
            StatsConfig cfg,
            Character owner,
            float baseHourlyChangeRateValue,
            float baseHourlyChangeRatePercentage,
            int baseValue,
            Stats name, 
            float? currentValue,
            List<Effect<StatsEffectTargets>>? effects = null
        ) : base(effects) {
            Cfg = cfg;
            Owner = owner;
            this.baseHourlyChangeRateValue = baseHourlyChangeRateValue;
            this.baseHourlyChangeRatePercentage = baseHourlyChangeRatePercentage;
            BaseValue = baseValue;
            Name = name; 
            CurrentValue = currentValue ?? Value;
            if (cfg.AttributeRefName.HasValue) {
                if (cfg.ValueScalar.HasValue) {
                    Owner.Attributes[ cfg.AttributeRefName.Value ].ModifierChanged += (oldValue, attribute) => {
                        IsValueDirty[StatsEffectTargets.Value] = true;
                    };
                }
                if (cfg.HourlyChangeRateScalar.HasValue) {
                    Owner.Attributes[cfg.AttributeRefName.Value].ModifierChanged += (oldValue, attribute) => {
                        IsValueDirty[StatsEffectTargets.Value] = true;
                    };
                }
            }
            Cfg.OnSetup?.Invoke(this);
        }

        /*  ==============   /
        /   Public Methods   /
        /   ==============  */

        public void PassTime(float minutes) {
            float changeRateValue =
                ( HourlyChangeRateValue + Value * HourlyChangeRatePercentage ) *
                minutes / TimeStandard.MinutesInHour;
            CurrentValue += Cfg.fApplyTemporalEffect(changeRateValue, minutes, Effects[StatsEffectTargets.CurrentValue]);
            PassEffectsTimes(minutes);
            TimePassed?.Invoke(minutes, this);
        }

        public void PassTurnTime() {
            throw new NotImplementedException();
        }

        /*  ===============   /
        /   Private Methods   /
        /   ===============  */
    }
}