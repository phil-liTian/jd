using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.Mall.Entity;
using Mc.Mall.MP.Repository;
using Mc.Mall.Service.ContractModel;
using MongoDB.Driver;
using MongoDB.Repository;
using Newtonsoft.Json;

namespace Mc.Mall.Mp.Console.PQR
{
    public class PQRService
    {

        private static PQRSceneRepo pqrSceneRepo
        {
            get
            {
                return RepositoryContainer.Resolve<PQRSceneRepo>();
            }
        }
        /// <summary>
        /// 序列化设置
        /// </summary>
        protected static readonly JsonSerializerSettings settings = new JsonSerializerSettings()
        {
            NullValueHandling = NullValueHandling.Ignore
        };


        public static async Task UpdateSysfunctionRes()
        {
            

            System.Console.WriteLine("更新程序启动...");
            var pqrScenes = await pqrSceneRepo.GetListAsync(m => m.PQRType == 2 );
            foreach (var pqrScene in pqrScenes)
            {
                long? sysfResID = null;
                try
                {
                    UpdateSysfunctionResRequest sysRequest = new UpdateSysfunctionResRequest();
                    List<SysfunctionResModel> updateList = new List<SysfunctionResModel>();
                    var sysfuncModel = new SysfunctionResModel()
                    {
                        CmsType = Mc.Mall.Enum.CmsType.CustomUrl,
                        ID = 0,
                        MallID = pqrScene.MallID,
                        OptionType = Mc.Mall.Enum.SysfuncOptionType.CustomUrl,
                        Url = pqrScene.URL
                    };

                    updateList.Add(sysfuncModel);
                    sysRequest.UpdateList = updateList;
                    var sysRes = Mc.Mall.Client.APIClient.GetInstance.UpdateSysfunctionRes(sysRequest);
                    if (sysRes.Code != 1)
                    {
                        System.Console.WriteLine(pqrScene.ID + "跳转链接sysfResID生成失败");
                        continue;
                    }
                    sysfResID = sysRes.Data[0];
                }
                catch (Exception e) {
                    System.Console.WriteLine("接口：UpdateSysfunctionRes调用失败："+e.Message);
                }

                var entity = await pqrSceneRepo.GetAsync(pqrScene.ID);
                entity.SysfunctionResID = sysfResID;
                entity.WeAppType = 0;
                await pqrSceneRepo.UpdateOneAsync(t => t.ID == entity.ID, entity);
                System.Console.WriteLine("ID:"+ pqrScene.ID+"更新成功");

            }
            System.Console.WriteLine("更新程序结束...");
        }


    }
}
