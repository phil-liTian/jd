using Microsoft.AspNetCore.Mvc.ModelBinding;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
namespace Mc.OpenPlatform.ClientApp.WebApi.Util
{
    public class CustomJsonModelBinder : IModelBinder
    {
        public async Task BindModelAsync(ModelBindingContext bindingContext)
        {
            var jsonString = await new StreamReader(bindingContext.HttpContext.Request.Body).ReadToEndAsync();

            // 这里可以添加预处理 JSON 字符串的逻辑
            string processedJson = PreprocessJson(jsonString);

            try
            {
                var obj = JsonSerializer.Deserialize(processedJson, bindingContext.ModelType, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true // 设置属性名称大小写不敏感
                });
                bindingContext.Result = ModelBindingResult.Success(obj);
            }
            catch (JsonException ex)
            {
                bindingContext.ModelState.AddModelError(bindingContext.ModelName, "Invalid JSON.");
                bindingContext.Result = ModelBindingResult.Failed();
            }
        }


        private string PreprocessJson(string json)
        {
            // 正则表达式用于找到键后面直接跟着逗号的模式
            string pattern = "(\"\\w+\":)(,)";
            string replacement = "$1null$2"; // 将空值替换为null
            string validJson = Regex.Replace(json, pattern, replacement);

            using var jsonDoc = JsonDocument.Parse(validJson);
            var root = jsonDoc.RootElement.Clone();
            var objBuilder = new System.Text.Json.Nodes.JsonObject();

            foreach (var prop in root.EnumerateObject())
            {
                string propName = prop.Name.ToLower();
                JsonElement element = prop.Value;

                // 检查值是否存在
                if (!objBuilder.ContainsKey(propName) && (element.ValueKind == JsonValueKind.Undefined || element.ValueKind == JsonValueKind.Null))
                {
                    // 设置为 null 或默认值
                    objBuilder.Add(propName, null);
                    continue;
                }

                try
                {
                    // 根据字段名，适用不同的处理逻辑
                    switch (propName)
                    {
                        case "isallsuccess":
                            try
                            {
                                objBuilder.Add(propName, element.ValueKind == JsonValueKind.String
                                    ? bool.Parse(element.GetString())
                                    : element.GetBoolean());
                            }catch(Exception ex)
                            {
                                objBuilder.Add(propName, true);
                            }
                            break;
                        case "crmshopid":
                            try
                            {
                                objBuilder.Add(propName, element.ValueKind == JsonValueKind.Number
                                    ? (element.GetRawText()).ToString()
                                    : element.GetString());
                            }
                            catch (Exception ex)
                            {
                                objBuilder.Add(propName, "");
                            }
                            break;
                        case "mcshopid":
                        case "verification":
                            try
                            {
                                objBuilder.Add(propName, element.ValueKind == JsonValueKind.Number
                                ? element.GetInt32()
                                : int.Parse(element.GetString()));
                            }
                            catch (Exception ex)
                            {
                                objBuilder.Add(propName, 0);
                            }
                            break;
                        default:
                            // 对于其他类型，尝试保留原始类型
                            if (objBuilder.ContainsKey(propName))
                            {
                                if (element.ValueKind != JsonValueKind.Null && objBuilder[propName] == null)
                                {
                                    objBuilder[propName] = JsonNode.Parse(element.GetRawText());
                                }
                            }
                            else
                            {
                                objBuilder.Add(propName, JsonNode.Parse(element.GetRawText()));
                            }
                            break;
                    }
                }
                catch
                {
                    // 在无法转换值时，添加默认值或 null
                    objBuilder.Add(propName, "");
                }
            }

            return objBuilder.ToString();
        }


    }
}
