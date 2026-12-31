﻿using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.CardVoucher.Entity;
using Mc.CardVoucher.Entity.CatManager;
using Mc.CardVoucher.MP.Repository.Log;
using Mc.CardVoucher.Repository.Mongo;
using MongoDB.Driver;

namespace Mc.CardVoucher.MP.Repository.CatManager
{
    //public class CatMallMiniAppConfigRepository : CardVoucherBaseRepositoryAsync_Mongo<CatMallMiniAppConfig, long>
    //{
    //    /// <summary>
    //    /// 新增商场MediaId的配置信息
    //    /// </summary>
    //    /// <param name="config">配置</param>
    //    /// <returns></returns>
    //    public async Task Add(CatMallMiniAppConfig config)
    //    {
    //        await InsertAsync(config);
    //    }

    //    /// <summary>
    //    /// 获取商场关于MediaId的配置信息
    //    /// </summary>
    //    /// <param name="mallID">商场ID</param>
    //    /// <returns></returns>
    //    public async Task<CatMallMiniAppConfig> Get(long mallID)
    //    {
    //        return await this.GetAsync(p => p.MallID == mallID);
    //    }

    //    /// <summary>
    //    /// 修改商场MediaId
    //    /// </summary>
    //    /// <param name="id"></param>
    //    /// <param name="mallId"></param>
    //    /// <param name="mediaId"></param>
    //    /// <returns></returns>
    //    public async Task<CatMallMiniAppConfig> UpdateMediaId(long id, long mallId, string mediaId)
    //    {
    //        var filter = Filter.Eq(nameof(CatMallMiniAppConfig.ID), id) & Filter.Eq(nameof(CatMallMiniAppConfig.MallID), mallId);
    //        var update = Update.Set(nameof(CatMallMiniAppConfig.ThumbMediaId), mediaId);
    //        return await base.FindOneAndUpdateAsync(filter: filter, update: update);
    //    }

    //}
}
