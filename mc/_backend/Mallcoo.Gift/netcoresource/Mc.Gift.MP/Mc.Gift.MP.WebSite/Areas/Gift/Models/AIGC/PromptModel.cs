using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.Gift.MP.WebSite.Areas.Gift.Models.AIGC
{
    public class PromptModel
    {
        public string  Id { get; set; }

        public string Act { get; set; }

        public string Prompt { get; set; }

        public PromptModel(string id, string act, string prompt) {
            Id = id;
            Act = act;
            Prompt = prompt;
        }
    }
}