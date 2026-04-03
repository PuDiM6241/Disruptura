using Disruptura.Constants;
using Disruptura.Models.Abstracts;
using System;

namespace Disruptura.Models {
    public enum AttributeEffectTargets {
        Value,
        Modifier,
    }

    internal class Attribute : Effectable<AttributeEffectTargets> {

        /*  ======   /
        /   Fields   / 
        /   ======  */

        private int baseValue;

        /*  ==================   /
        /   Private Properties   /
        /   ==================  */
        private int BaseValue {
            get { return baseValue; }
            set {
                int oldValue = baseValue;
                BaseValueChanged?.Invoke(oldValue, this);
                baseValue = value;
            }
        }

        /*  =================   /
        /   Public Properties   /
        /   =================  */

        public Attributes Name { get; }
        
        public int Value {
            //Só precisa recalcular se os efeitos, ou a base mudou.
            get{
                if ( IsValueDirty[AttributeEffectTargets.Value] ) {
                    float oldValue = ValuesCache[AttributeEffectTargets.Value];
                    IsValueDirty[AttributeEffectTargets.Value] = false;
                    ValuesCache[AttributeEffectTargets.Value] = fApplyEffects(
                        BaseValue,
                        Effects[AttributeEffectTargets.Value]?.Where(e => e.IsActive) ?? []
                    );
                    ValueChanged?.Invoke((int)oldValue, this);
                }
                return (int)ValuesCache[AttributeEffectTargets.Value];
            }
        }
        public int Modifier {
            //Precisa recalcular se o Value mudou.
            get {
                if ( IsValueDirty[AttributeEffectTargets.Modifier] ) {
                    float oldValue = ValuesCache[AttributeEffectTargets.Modifier];
                    IsValueDirty[AttributeEffectTargets.Modifier] = false;
                    ValuesCache[AttributeEffectTargets.Modifier] = fApplyEffects(
                        getWeightedScaling(Value),//Isso seria o valor base do modifcador sem efeitos.
                        Effects[AttributeEffectTargets.Modifier]?.Where(e => e.IsActive) ?? []
                    );
                    ModifierChanged?.Invoke((int)oldValue, this);
                }
                return (int)ValuesCache[AttributeEffectTargets.Modifier];
            }
        }

        /* ======  /
        /  Events  /
        /  ====== */

        public event Action<int, Attribute>? BaseValueChanged;//valor antigo, referencia do atributo
        public event Action<int, Attribute>? ValueChanged;//valor antigo, referencia do atributo
        public event Action<int, Attribute>? ModifierChanged;//valor antigo, referencia do atributo

        /*  ===========   /
        /   Constructor   /
        /   ===========  */

        public Attribute(
            Attributes name,
            int baseValue,
            List<Effect<AttributeEffectTargets>>? effects = null
        ) : base( effects ) {

            Name = name;
            BaseValue = baseValue;

            BaseValueChanged = (int oldValue, Attribute AttributeRef) => {
                IsValueDirty[AttributeEffectTargets.Value] = true;
            };

            ValueChanged = (int oldValue, Attribute AttributeRef) => {
                IsValueDirty[AttributeEffectTargets.Modifier] = true;
            };

        }

        /*  ==============   /
        /   Public Methods   /
        /   ==============  */

        public static int getWeightedScaling(int baseNum) {

            //Usado para Modificador e Escalar
            int difficultyLevelPassed = (int)Math.Floor(Math.Sqrt((2.0 * baseNum) / 5.0));//Estimativa de nivel atual.
            int difficultyLevelTotalCost = (int)(5 * difficultyLevelPassed + (5.0 / 2.0) * difficultyLevelPassed * (difficultyLevelPassed + 1));//custo total até chegar ate o nivel de dificuldade.

            //Isso é uma correçao caso esteja fora, a aproximaçao pode errar para +1 do que realmente é.
            if (difficultyLevelTotalCost > baseNum) {
                difficultyLevelPassed--;
                difficultyLevelTotalCost = (int)(5 * difficultyLevelPassed + (5.0 / 2.0) * difficultyLevelPassed * (difficultyLevelPassed + 1));
            }

            //-10 é o valor inicial, cada de dificuldade passada ganha 5.
            //O resto é o valor que sobra dividido pelo nivel atual que é +1 da quantidade de niveis passados.
            return -10 + (5 * difficultyLevelPassed) + ((baseNum - difficultyLevelTotalCost) / (1 + difficultyLevelPassed));

        }

        /*  ===============   /
        /   Private Methods   /
        /   ===============  */

    }
}