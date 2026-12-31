using System;
using System.Collections.Generic;
using System.Text;

namespace Mc.Gift.MP.ContractModel.AIGC
{
    public class LabelModel
    {
        public int Id { get; set; }

        public string Name { get; set; }

        public LabelModel(int id, string name)
        {
            Id = id;
            Name = name;
        }
    }
}
