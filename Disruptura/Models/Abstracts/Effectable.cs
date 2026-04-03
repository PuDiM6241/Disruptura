using Disruptura.Constants;
using Disruptura.Constants.Effect;
using Disruptura.Models;

namespace Disruptura.Models.Abstracts {

    internal abstract class Effectable<TargetType>
    where TargetType : Enum {

        /*  ======   /
        /   Fields   / 
        /   ======  */

        public readonly Dictionary<TargetType, List<Effect<TargetType>>> Effects = new();

        protected readonly Dictionary<TargetType, bool> IsValueDirty = new();

        protected readonly Dictionary<TargetType, float> ValuesCache = new();

        protected static readonly fApplyEffectsDelegate fApplyEffects = EffectStandard.fApplyEffectsFunctions[EffectStandard.universalEffectCalcFunctionType];

        /*  ==================   /
        /   Private Properties   /
        /   ==================  */

        /*  =================   /
        /   Public Properties   /
        /   =================  */

        /* ======  /
        /  Events  /
        /  ====== */

        // Em events adicionar eventos de mudanca de valor para sujar o value do cache para ser recalculado;

        /*  ===========   /
        /   Constructor   /
        /   ===========  */

        protected Effectable(List<Effect<TargetType>>? effects = null) {
            foreach (TargetType target in Enum.GetValues(typeof(TargetType))) {
                Effects[target] = new List<Effect<TargetType>>();
                IsValueDirty[target] = true;
                ValuesCache[target] = 0f;
            }

            if (effects != null) {
                AddEffects(effects);
            }
        }

        /*  ==============   /
        /   Public Methods   /
        /   ==============  */

        public virtual void AddEffect(Effect<TargetType> effect) {
            AddEffects(new List<Effect<TargetType>> { effect });
        }

        public virtual void RemoveEffect(Effect<TargetType> effect) {
            RemoveEffects(new List<Effect<TargetType>> { effect });
        }

        public virtual void AddEffects(List<Effect<TargetType>> effects) {

            foreach (var e in effects) {

                if (!Effects.ContainsKey(e.Target))
                    Effects[e.Target] = new List<Effect<TargetType>>();

                Effects[e.Target].Add(e);

                IsValueDirty[e.Target] = true;
            }
        }

        public virtual void RemoveEffects(List<Effect<TargetType>> effects) {

            foreach (var e in effects) {
                if (Effects.TryGetValue(e.Target, out var list)) {
                    list.Remove(e);

                    IsValueDirty[e.Target] = true;
                }
            }
        }

        /*  ===============   /
        /   Private Methods   /
        /   ===============  */

        protected void PassEffectsTimes(float minutes) {
            foreach (KeyValuePair<TargetType, List<Effect<TargetType>>> pair in Effects) {

                pair.Value.ForEach(e => e.PassTime(minutes));
                pair.Value.RemoveAll(e => e.IsExpired);

                //OBS estou sujando todos os valores porque se o effectType for != fixed, o tempo percorrido pode alterar o valor do effect.
                IsValueDirty[pair.Key] = true;
            }
        }
    }
}