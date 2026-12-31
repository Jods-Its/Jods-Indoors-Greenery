using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

using System.Text.Json;
using MelonLoader;
using ModData;

namespace IndoorsGreenery.ModData
{
    internal class SaveLoad
    {
        ModDataManager dm = new ModDataManager("Indoors Greenery", false);

        Dictionary<string, string> dataDict = new Dictionary<string, string>();

        public void Save(string data, string suffix)
        {

            if (dataDict.ContainsKey(suffix))
            {
                dataDict[suffix] = data;
            }
            else
            {
                dataDict.Add(suffix, data);
            }

            string? dataDictString;

            dataDictString = JsonSerializer.Serialize(dataDict);

            dm.Save(dataDictString);
        }

        public string LoadIndoorsGreeneryData(string suffix)
        {
            bool flag = LoadDataStruct();

            //if no data exists at all, don't try looking for individual identifiers/items OR if the individual identifier/item cannot be found
            if (!flag || !dataDict.ContainsKey(suffix)) return null;

            string? jsonData = null;
            try
            {
                jsonData = dataDict[suffix];
            }
            catch (Exception e)
            {
                MelonLogger.Error("Unable to fetch planter data from data dictionary, returning null");
            }

            return jsonData;
        }

        public bool LoadDataStruct()
        {
            string? jsonDataStruct = dm.Load();

            if (jsonDataStruct is null)
            {
                return false;
            }

            dataDict = JsonSerializer.Deserialize<Dictionary<string, string>>(jsonDataStruct);
            return true;
        }

    }
}
