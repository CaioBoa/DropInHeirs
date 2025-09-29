using System.Collections.Generic;
using UnityEngine;

namespace Autobattler2D.Core
{
    [CreateAssetMenu(fileName = "StatusCatalog", menuName = "Autobattler/Status/Catalog", order = 200)]
    public class StatusCatalog : ScriptableObject
    {
        public List<Status> Entries = new();
    }
}