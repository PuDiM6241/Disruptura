using System;
using System.Collections.Generic;
using System.Text;
using Disruptura.Models;

namespace Disruptura.Constants {

    public enum Stats {
        Health,
        See,
        Stamina,
        wheight,
        Hunger,
        Thirst,
        Sleepness,
        Sanity,
        Wetness,
        Temperature,
    }
    public enum SetCurrentFunctionType {
        ClampToValue,
        Health,

    }

    enum ScaleFunctionType {
        Null,//não vai ser usado por eficiencia mas pode ser usado para "desativar" escalamento.
        Linear,
        Exponential,
    }

    delegate float fScaleFunctionDelegate(float baseValue,
        (float negMod, float posMod, int difficulty) scalar,
        float modifier
    );


    delegate (float? Value, float? Percentage)  ((float? Value, float? Percentage)? newValues, Status statsRef);
    delegate float fStatsDelegate(float? oldValue, Status statsRef);
    delegate float fApplyTemporalEffectDelegate(float baseValue, float minutes, List<Effect<StatsEffectTargets>> effects);

    internal static class StatsStandard {

        static readonly Dictionary<Stats, (float negMod, float posMod, int difficulty)> ValueScalar = new() {
            { Stats.Health,     (-1f,   3f,  1) },
            { Stats.See,        (-15f, 30f,  2) },
            { Stats.Stamina,    (-5f,  10f,  2) },
            { Stats.wheight,    (-5f,  10f,  1) },
            { Stats.Hunger,     (0.8f, 1.2f, 1) },
            { Stats.Thirst,     (0.8f, 1.2f, 1) },
            { Stats.Sleepness,  (0.8f, 1.2f, 1) },
            { Stats.Sanity,     (-5f,  5f,  1) },
            { Stats.Wetness,    (0f,   0f,  0) },
            { Stats.Temperature,(0f,  0f,  0) },
        };

        static readonly Dictionary<Stats, (float negMod, float posMod, int difficulty)> HourlyChangeRateScalar = new() {
            { Stats.Health,     ( -(0.4f / TimeStandard.HoursInDay), (5f / TimeStandard.HoursInDay), 1 ) },
            { Stats.See,        (0f, 0f, 0) },
            { Stats.Stamina,    (0f, 0f, 0) },
            { Stats.wheight,    (0f, 0f, 0) },
            { Stats.Hunger,     (1.2f, 0.8f, 1) },
            { Stats.Thirst,     (1.2f, 0.8f, 1) },
            { Stats.Sleepness,  (1.2f, 0.8f, 1) },
            { Stats.Sanity,     (0f, 0f, 0) },
            { Stats.Wetness,    (0f, 0f, 0) },
            { Stats.Temperature,(0.8f, 1.5f, 1) },
        };

        public static Dictionary<SetCurrentFunctionType, fStatsDelegate> SetCurrentFunctions = new() {
            {
                SetCurrentFunctionType.ClampToValue,
                (float? oldValue, Status statsRef) => {
                    return Math.Clamp(oldValue ?? 0, 0, statsRef.Value);
                }
            },
            {
                SetCurrentFunctionType.Health,
                (float? oldValue, Status statsRef) => {
                    /*
                        Implementar uma funcao que debuffa enquanto esta em vida baixa.
                    */
                    if (!oldValue.HasValue) {
                        Console.WriteLine("Valor nulo recebido em SetCurrentFunctionType.Health em SetCurrentFunctions");
                        oldValue = 0;
                    }


                    if( oldValue < statsRef.Value * 0.5 ) {// se for menor que 50%

                    } else {

                    }
                    return Math.Clamp((float)oldValue, 0, statsRef.Value);
                }
            }
        };

        public static Dictionary<ScaleFunctionType, fScaleFunctionDelegate> fScaleFunctions = new() {
            {
                ScaleFunctionType.Null,
                (float baseNum,
                (float negMod, float posMod, int difficulty) scalar,
                float modifier) => {
                    return baseNum;
                }
            },
            {
                ScaleFunctionType.Linear,
                (float baseNum,
                (float negMod, float posMod, int difficulty) scalar,
                float modifier) => {
                    return baseNum + (
                        ( modifier >= 0 ? scalar.posMod : scalar.negMod ) *
                        ( modifier / scalar.difficulty )
                    );
                }
            },
            {
                ScaleFunctionType.Exponential,
                (float baseNum,
                (float negMod, float posMod, int difficulty) scalar,
                float modifier) => {
                    return baseNum * (
                        (float)Math.Pow(
                            ( modifier >= 0 ? scalar.posMod : scalar.negMod ),
                            ( modifier / scalar.difficulty )
                        )
                    );
                }
            }
        };

        public static readonly Dictionary<Stats, StatsConfig> Configs = new() {
        {
            Stats.Health,
            new StatsConfig(
                attributeRefName: Attributes.Resistence,
                fCurrentValueSet: SetCurrentFunctions[SetCurrentFunctionType.Health],
                fGetValue: (float? oldValue, Status statsRef) => {
                    int modifier = statsRef.Owner.Attributes[Attributes.Resistence].Modifier;
                    return fScaleFunctions[ScaleFunctionType.Linear](
                        statsRef.BaseValue,
                        ValueScalar[Stats.Health],
                        modifier
                    );
                },
                fGetChangeRateValue: (float? oldValue, Status statsRef) => {
                    int modifier = statsRef.Owner.Attributes[Attributes.Resistence].Modifier;
                    return fScaleFunctions[ScaleFunctionType.Linear](
                        statsRef.baseHourlyChangeRateValue,
                        HourlyChangeRateScalar[Stats.Health],
                        modifier
                    );
                },
                fGetChangeRatePercentage: (float? oldValue, Status statsRef) => {
                    int modifier = statsRef.Owner.Attributes[Attributes.Resistence].Modifier;
                    return fScaleFunctions[ScaleFunctionType.Linear](
                        statsRef.baseHourlyChangeRatePercentage,
                        HourlyChangeRateScalar[Stats.Health],
                        modifier
                    );
                },
                fApplyTemporalEffect: null,
                onSetup: null,

                valueScalar: ValueScalar[Stats.Health],
                hourlyChangeRateScalar: HourlyChangeRateScalar[Stats.Health]
            )
        },
        {
            Stats.See,
            new StatsConfig(
                attributeRefName: Attributes.Seele,
                fCurrentValueSet: null,
                fGetValue: (float? oldValue, Status statsRef) => {
                    int modifier = statsRef.Owner.Attributes[Attributes.Seele].Modifier;
                    return fScaleFunctions[ScaleFunctionType.Linear](
                        statsRef.BaseValue,
                        ValueScalar[Stats.See],
                        modifier
                    );
                },
                fGetChangeRateValue: null,
                fGetChangeRatePercentage: null,
                fApplyTemporalEffect: null,
                onSetup: null,
                valueScalar: ValueScalar[Stats.See],
                hourlyChangeRateScalar: null
            )
        },
        {
            Stats.Stamina,
            new StatsConfig(
                attributeRefName: Attributes.Resistence,
                fCurrentValueSet: null,
                fGetValue: (float? oldValue, Status statsRef) => {
                    int modifier = statsRef.Owner.Attributes[Attributes.Resistence].Modifier;
                    return fScaleFunctions[ScaleFunctionType.Linear](
                        statsRef.BaseValue,
                        ValueScalar[Stats.Stamina],
                        modifier
                    );
                },
                fGetChangeRateValue: null,
                fGetChangeRatePercentage: null,
                fApplyTemporalEffect: null,
                onSetup: null,
                valueScalar: ValueScalar[Stats.Stamina],
                hourlyChangeRateScalar: null
            )
        },
        {
            Stats.wheight,
            new StatsConfig(
                attributeRefName: Attributes.Strength,
                fCurrentValueSet: null,
                fGetValue: (float? oldValue, Status statsRef) => {
                    int modifier = statsRef.Owner.Attributes[Attributes.Strength].Modifier;
                    return fScaleFunctions[ScaleFunctionType.Linear](
                        statsRef.BaseValue,
                        ValueScalar[Stats.wheight],
                        modifier
                    );
                },
                fGetChangeRateValue: null,
                fGetChangeRatePercentage: null,
                fApplyTemporalEffect: null,
                onSetup: null,
                valueScalar: ValueScalar[Stats.wheight],
                hourlyChangeRateScalar: null
            )
        },
        {
            Stats.Hunger,
            new StatsConfig(
                attributeRefName: Attributes.Resistence,
                fCurrentValueSet: null,
                fGetValue: (float? oldValue, Status statsRef) => {
                    int modifier = statsRef.Owner.Attributes[Attributes.Resistence].Modifier;
                    return fScaleFunctions[ScaleFunctionType.Exponential](
                        statsRef.BaseValue,
                        ValueScalar[Stats.Hunger],
                        modifier
                    );
                },
                fGetChangeRateValue: (float? oldValue, Status statsRef) => {
                    int modifier = statsRef.Owner.Attributes[Attributes.Resistence].Modifier;
                    return fScaleFunctions[ScaleFunctionType.Exponential](
                        statsRef.baseHourlyChangeRateValue,
                        HourlyChangeRateScalar[Stats.Hunger],
                        modifier
                    );
                },
                fGetChangeRatePercentage: (float? oldValue, Status statsRef) => {
                    int modifier = statsRef.Owner.Attributes[Attributes.Resistence].Modifier;
                    return fScaleFunctions[ScaleFunctionType.Exponential](
                        statsRef.baseHourlyChangeRatePercentage,
                        HourlyChangeRateScalar[Stats.Hunger],
                        modifier
                    );
                },
                fApplyTemporalEffect: null,
                onSetup: null,
                valueScalar: ValueScalar[Stats.Hunger],
                hourlyChangeRateScalar: HourlyChangeRateScalar[Stats.Hunger]
            )
        },
        {
            Stats.Thirst,
            new StatsConfig(
                attributeRefName: Attributes.Resistence,
                fCurrentValueSet: null,
                fGetValue: (float? oldValue, Status statsRef) => {
                    int modifier = statsRef.Owner.Attributes[Attributes.Resistence].Modifier;
                    return fScaleFunctions[ScaleFunctionType.Exponential](
                        statsRef.BaseValue,
                        ValueScalar[Stats.Thirst],
                        modifier
                    );
                },
                fGetChangeRateValue: (float? oldValue, Status statsRef) => {
                    int modifier = statsRef.Owner.Attributes[Attributes.Resistence].Modifier;
                    return fScaleFunctions[ScaleFunctionType.Exponential](
                        statsRef.baseHourlyChangeRateValue,
                        HourlyChangeRateScalar[Stats.Thirst],
                        modifier
                    );
                },
                fGetChangeRatePercentage: (float? oldValue, Status statsRef) => {
                    int modifier = statsRef.Owner.Attributes[Attributes.Resistence].Modifier;
                    return fScaleFunctions[ScaleFunctionType.Exponential](
                        statsRef.baseHourlyChangeRatePercentage,
                        HourlyChangeRateScalar[Stats.Thirst],
                        modifier
                    );
                },
                fApplyTemporalEffect: null,
                onSetup: null,
                valueScalar: ValueScalar[Stats.Thirst],
                hourlyChangeRateScalar: HourlyChangeRateScalar[Stats.Thirst]
            )
        },
        {
            Stats.Sleepness,
            new StatsConfig(
                attributeRefName: Attributes.Resistence,
                fCurrentValueSet: null,
                fGetValue: (float? oldValue, Status statsRef) => {
                    int modifier = statsRef.Owner.Attributes[Attributes.Resistence].Modifier;
                    return fScaleFunctions[ScaleFunctionType.Exponential](
                        statsRef.BaseValue,
                        ValueScalar[Stats.Sleepness],
                        modifier
                    );
                },
                fGetChangeRateValue: (float? oldValue, Status statsRef) => {
                    int modifier = statsRef.Owner.Attributes[Attributes.Resistence].Modifier;
                    return fScaleFunctions[ScaleFunctionType.Exponential](
                        statsRef.baseHourlyChangeRateValue,
                        HourlyChangeRateScalar[Stats.Sleepness],
                        modifier
                    );
                },
                fGetChangeRatePercentage: (float? oldValue, Status statsRef) => {
                    int modifier = statsRef.Owner.Attributes[Attributes.Resistence].Modifier;
                    return fScaleFunctions[ScaleFunctionType.Exponential](
                        statsRef.baseHourlyChangeRatePercentage,
                        HourlyChangeRateScalar[Stats.Sleepness],
                        modifier
                    );
                },
                fApplyTemporalEffect: null,
                valueScalar: ValueScalar[Stats.Sleepness],
                onSetup: null,
                hourlyChangeRateScalar: HourlyChangeRateScalar[Stats.Sleepness]
            )
        },
        {
            Stats.Sanity,
            new StatsConfig(
                attributeRefName: Attributes.Intelligence,
                fCurrentValueSet: null,
                fGetValue: (float? oldValue, Status statsRef) => {
                    int modifier = statsRef.Owner.Attributes[Attributes.Intelligence].Modifier;
                    return fScaleFunctions[ScaleFunctionType.Linear](
                        statsRef.BaseValue,
                        ValueScalar[Stats.Sanity],
                        modifier
                    );
                },
                fGetChangeRateValue: null,
                fGetChangeRatePercentage: null,
                fApplyTemporalEffect: null,
                onSetup: null,
                valueScalar: ValueScalar[Stats.Sanity],
                hourlyChangeRateScalar: null
            )
        },
        {
            Stats.Wetness,
            new StatsConfig(
                attributeRefName: null,
                fCurrentValueSet: null,
                fGetValue: null,
                fGetChangeRateValue: null,
                fGetChangeRatePercentage: null,
                fApplyTemporalEffect: null,
                onSetup: null,
                valueScalar: null,
                hourlyChangeRateScalar: null
            )
        },
        {
            Stats.Temperature,
            new StatsConfig(
                attributeRefName: Attributes.Resistence,
                fCurrentValueSet: null,
                fGetValue: null,
                fGetChangeRateValue: (float? oldValue, Status statsRef) => {
                    int modifier = statsRef.Owner.Attributes[Attributes.Resistence].Modifier;
                    return fScaleFunctions[ScaleFunctionType.Exponential](
                        statsRef.baseHourlyChangeRateValue,
                        HourlyChangeRateScalar[Stats.Temperature],
                        modifier
                    );
                },
                fGetChangeRatePercentage: (float? oldValue, Status statsRef) => {
                    int modifier = statsRef.Owner.Attributes[Attributes.Resistence].Modifier;
                    return fScaleFunctions[ScaleFunctionType.Exponential](
                        statsRef.baseHourlyChangeRatePercentage,
                        HourlyChangeRateScalar[Stats.Temperature],
                        modifier
                    );
                },
                fApplyTemporalEffect: null,
                onSetup: null,
                valueScalar: null,
                hourlyChangeRateScalar: HourlyChangeRateScalar[Stats.Temperature]
            )
        }
        };
    }
}
