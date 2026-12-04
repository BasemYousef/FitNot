/*           INFINITY CODE          */
/*     https://infinity-code.com    */

using UnityEngine;

namespace InfinityCode.UltimateEditorEnhancer
{
    public partial class Compatibility
    {
        public static int GetInstanceID(Object obj)
        {
#if UNITY_6000_4_OR_NEWER
            return ReferenceEquals(obj, null) ? 0 : EntityToInstance(obj.GetEntityId());
#else
            return obj.GetInstanceID();
#endif
        }

#if UNITY_6000_3_OR_NEWER
        // shortcut: Unity 6.6 EntityIds no longer fit in an int; we use the low 32 bits (unique per live object, stable across domain reloads)
        // and remember the full id for reverse lookup, so an int seen only before a domain reload resolves to None. Upgrade by porting UEE to EntityId.
        private static readonly System.Collections.Generic.Dictionary<int, EntityId> entityIdsByIntId = new System.Collections.Generic.Dictionary<int, EntityId>();

        public static int EntityToInstance(EntityId id)
        {
            if (id == EntityId.None) return 0;
            int i = unchecked((int)(uint)EntityId.ToULong(id));
            entityIdsByIntId[i] = id;
            return i;
        }

        public static EntityId InstanceToEntity(int id)
        {
            EntityId e;
            return entityIdsByIntId.TryGetValue(id, out e) ? e : EntityId.None;
        }
#endif
    }
}