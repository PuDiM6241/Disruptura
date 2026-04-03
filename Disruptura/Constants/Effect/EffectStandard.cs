using Disruptura.Models.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace Disruptura.Constants.Effect {
    public enum EffectType {
        Slow,
        Fast,
        Fixed,
    }

    public enum ApplyEffectFunctionType {
        MultFirst,//Multiplica tudo soma Tudo depois. "Menores valores possiveis, Ordem dos efeitos nao faz a diferença."
        MultFirstMixed,// Multiplica, depois soma para cada efeito. "valores intermediarios baixos, Ordem dos efeitos faz a diferença."
        SumFirstMixed,// Soma, depois Multiplica para cada efeito. "valores intermediarios altos, Ordem dos efeitos faz a diferença."
        SumFirst,//Soma tudo Multiplica tudo depois. "Maiores valores possiveis"Menores valores possiveis, Ordem dos efeitos nao faz a diferença."
    }

    delegate float fApplyEffectsDelegate( 
        float baseNum,
        IEnumerable<IEffect>? effects
    );

    internal static class EffectStandard {
        public const float bellIntensity = 4f;// Ajusta a largura da curva bell, numero maior picos mais fortes e cantos mais fracos
        public const float slowBellOffSet = 0.8f;// Valor entre 0 e 1 que desloca a curva bell para esquerda ou direita, afetando quando o efeito atinge o pico
        public const float slowPoisonMult = 1.4f;// Valor que da um multiplicador no valor final do efeito para efeitos lentos
        public const float fastBellOffSet = 0.4f;// Valor entre 0 e 1 que desloca a curva bell para esquerda ou direita, afetando quando o efeito atinge o pico
        public const float fastPoisonMult = 1.2f;// Valor que da um multiplicador no valor final do efeito para efeitos rapidos
        public const float minPoisonValuePercentage = 0.2f;// Valor entre 0 e 1 que defini o valor minimo do efeito em porcentagem do valor, em efefitos nao fixos

        public const ApplyEffectFunctionType universalEffectCalcFunctionType = ApplyEffectFunctionType.SumFirstMixed;

        public static Dictionary<ApplyEffectFunctionType, fApplyEffectsDelegate> fApplyEffectsFunctions = new() {
            {
                ApplyEffectFunctionType.MultFirst,
                (float baseNum, IEnumerable<IEffect>? effects) => {
                    float multiplier = 1;
                    float adder = 0;
                    if (effects != null) {
                        foreach (var effect in effects) {
                            multiplier *= effect.TurnValueModifier.Percentage;
                            adder += effect.TurnValueModifier.Value;
                        }
                    }
                    return (baseNum * multiplier) + adder;
                }
            },
            {
                ApplyEffectFunctionType.MultFirstMixed,
                (float baseNum, IEnumerable<IEffect>? effects) => {
                    if (effects != null) {
                        foreach (var effect in effects) {
                            baseNum = (baseNum * effect.TurnValueModifier.Percentage) + effect.TurnValueModifier.Value;
                        }
                    }
                    return baseNum;
                }
            },
            {
                ApplyEffectFunctionType.SumFirstMixed,
                (float baseNum, IEnumerable<IEffect>? effects) => {
                    float result = baseNum;
                    if (effects != null) {
                        foreach (var effect in effects) {
                            result = (result + effect.TurnValueModifier.Value) * effect.TurnValueModifier.Percentage;
                        }
                    }
                    return result;
                }
            },
            {
                ApplyEffectFunctionType.SumFirst,
                (float baseNum, IEnumerable<IEffect>? effects) => {
                    float multiplier = 1;
                    float adder = 0;
                    if (effects != null) {
                        foreach (var effect in effects) {
                            multiplier *= effect.TurnValueModifier.Percentage;
                            adder += effect.TurnValueModifier.Value;
                        }
                    }
                    return (baseNum + adder) * multiplier;
                }
            },
        };
    }
}
