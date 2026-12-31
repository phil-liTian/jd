using System;
using System.Collections.Generic;
using System.Text;

namespace Mc.Gift.MP.ContractModel.AIGC
{
    public class PromptModel
    {
        public string Id { get; set; }

        public string Act { get; set; }

        public string Prompt { get; set; }

        public PromptModel(string id, string act, string prompt)
        {
            Id = id;
            Act = act;
            Prompt = prompt;
        }
    }
}
