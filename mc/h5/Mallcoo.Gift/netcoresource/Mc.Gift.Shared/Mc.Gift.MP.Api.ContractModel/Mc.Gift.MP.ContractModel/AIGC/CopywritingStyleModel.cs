using System;
using System.Collections.Generic;
using System.Text;

namespace Mc.Gift.MP.ContractModel.AIGC
{
    public class CopywritingStyleModel
    {
        public int Id { get; set; }

        public string Name { get; set; }

        public CopywritingStyleModel(int id, string name)
        {
            Id = id;
            Name = name;
        }
    }
}
