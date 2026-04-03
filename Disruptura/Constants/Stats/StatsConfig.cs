using Disruptura.Models;
using Disruptura.Models.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace Disruptura.Constants {
    internal class StatsConfig {

        public readonly Attributes? AttributeRefName;
        public readonly fStatsDelegate fCurrentValueSet;
        public readonly fStatsDelegate fGetValue;
        public readonly fStatsDelegate fGetChangeRateValue;
        public readonly fStatsDelegate fGetChangeRatePercentage;
        public readonly fApplyTemporalEffectDelegate fApplyTemporalEffect;//Unico e necessario para Status, não pensei num jeito de conseguir implementar isso com o Effectable.
        public readonly Action<Status>? OnSetup;

        public readonly ( float negMod, float posMod, int difficulty )? ValueScalar;
        public readonly ( float negMod, float posMod, int difficulty )? HourlyChangeRateScalar;


        public StatsConfig(

            Attributes? attributeRefName,
            fStatsDelegate? fCurrentValueSet,
            fStatsDelegate? fGetValue,
            fStatsDelegate? fGetChangeRateValue,
            fStatsDelegate? fGetChangeRatePercentage,
            fApplyTemporalEffectDelegate? fApplyTemporalEffect,
            Action<Status>? onSetup,

            ( float negMod, float posMod, int difficulty )? valueScalar,
            ( float negMod, float posMod, int difficulty )? hourlyChangeRateScalar

        ) {

            this.fCurrentValueSet = fCurrentValueSet ?? StatsStandard.SetCurrentFunctions[ SetCurrentFunctionType.ClampToValue ];

            this.fGetValue = fGetValue ?? (( newValue, statsRef ) => {
                return statsRef.BaseValue;
            });

            this.fGetChangeRateValue = fGetChangeRateValue ?? ((newValue, statsRef) => {
                return statsRef.baseHourlyChangeRateValue;
            });

            this.fGetChangeRatePercentage = fGetChangeRatePercentage ?? ((newValue, statsRef) => {
                return statsRef.baseHourlyChangeRatePercentage;
            });

            this.fApplyTemporalEffect = fApplyTemporalEffect ?? ((baseValue, minutes, effects) => {
                (float Value, float Percentage) accumulated;
                foreach (Effect<StatsEffectTargets> e in effects) {
                    accumulated = e.Simulate(minutes);
                    //e.PassTime(minutes); não passa o tempo porque outra funcao faz isso essa aqui só aplica
                    //Por padrão e não flexivel o efeito esta sendo aplicado como MixedSumFirst.
                    baseValue = ((baseValue + accumulated.Value) * accumulated.Percentage);
                }
                return baseValue;
            });

            OnSetup = onSetup;

            ValueScalar = valueScalar;
            HourlyChangeRateScalar = hourlyChangeRateScalar;
        }
    }
}
