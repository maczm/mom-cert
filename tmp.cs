var A = new[] { "aa", "bb" };
var B = new[] { "一般", "强制" };
var C = new[] { "1,2,3", "4,5,6" };

var dict = new System.Collections.Generic.Dictionary<string, object>();
for (int i = 0; i < A.Length; i++)
{
    dict[A[i]] = new
    {
        rule = B[i],
        value = C[i].Split(',')
    };
}

string json = Newtonsoft.Json.JsonConvert.SerializeObject(dict);
System.Console.WriteLine(json);

//   输出结果：
//   {"aa":{"rule":"一般","value":["1","2","3"]},"bb":{"rule":"强制","value":["4","5","6"]}}


var obj1 = Newtonsoft.Json.Linq.JObject.Parse(json1);
var obj2 = Newtonsoft.Json.Linq.JObject.Parse(json2);
var err_msg = new System.Collections.Generic.List<string>();

foreach (var prop in obj2)
{
    var key = prop.Key;
    if (obj1[key] != null)
    {
        var rule = obj1[key]["rule"].ToString();
        var valueArr = obj1[key]["value"];
        var target = prop.Value.ToString();

        var found = false;
        foreach (var v in valueArr)
        {
            var val = v.ToString();
            if (rule == "特殊")
            {
                var len = val.Length > 8 ? 8 : val.Length;
                if (target.Length >= len && target.Substring(0, len) == val.Substring(0, len)) { found = true; break; }
            }
            else
            {
                if (val == target) { found = true; break; }
            }
        }

        if (!found && rule == "强制")
        {
            var vals = new System.Collections.Generic.List<string>();
            foreach (var v in valueArr) { vals.Add("\"" + v.ToString() + "\""); }
            err_msg.Add(key + " 的值 " + target + " 不在公告值内");
        }
    }
}