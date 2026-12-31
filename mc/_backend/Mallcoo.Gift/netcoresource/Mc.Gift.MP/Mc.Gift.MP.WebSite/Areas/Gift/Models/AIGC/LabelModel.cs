using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.Gift.MP.WebSite.Areas.Gift.Models.AIGC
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