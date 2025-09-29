using System.Collections.Generic;
using UnityEngine;

namespace Autobattler2D.Core
{
    public static class StatusRegistry
    {
        private static Dictionary<string, Status> _lookup;

        public static void Initialize(StatusCatalog catalog)
        {
            if (catalog == null)
            {
                _lookup = null;
                return;
            }

            _lookup ??= new Dictionary<string, Status>();
            _lookup.Clear();

            foreach (var status in catalog.Entries)
            {
                if (status == null || string.IsNullOrEmpty(status.Id))
                    continue;

                if (_lookup.ContainsKey(status.Id))
                {
                    Debug.LogWarning($"StatusRegistry: duplicate status id '{status.Id}' detected. Keeping last reference.");
                }

                _lookup[status.Id] = status;
            }
        }

        public static Status Resolve(string id)
        {
            if (string.IsNullOrEmpty(id) || _lookup == null)
                return null;

            if (!_lookup.TryGetValue(id, out var status))
            {
                Debug.LogWarning($"StatusRegistry: unknown status id '{id}'.");
                return null;
            }

            return status;
        }
    }
}
