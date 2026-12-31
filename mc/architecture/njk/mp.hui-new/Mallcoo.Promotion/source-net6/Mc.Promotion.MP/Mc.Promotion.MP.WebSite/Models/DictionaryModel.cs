namespace Mc.Promotion.MP.WebSite.Models
{
    public class DictionaryModel
    {
        public string id { get;set; }
        public string name { get;set; }

        public DictionaryModel() { }
        public DictionaryModel(string id,string name) {
            this.id = id;
            this.name = name;
        }
    }
}
