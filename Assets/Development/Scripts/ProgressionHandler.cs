using System.Collections.Generic;

namespace Packing.Utils
{
    public interface ProgressionHandler
    {
        public List<ItemType> ItemsToSave { get; set; }
    }
}