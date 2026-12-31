using Mc.Custom.Entity.CDGHTD;
using Mc.Custom.Entity.FYZHLS;
using Mc.Custom.MP.Business.FYZHLS;
using Mc.Custom.MP.Repository.CDGHTD;
using Mc.Custom.MP.WebSite.Models.Member;
using Mc.Custom.MP.WebSite.Util;
using Mc.Mall.Code;
using Mc.MallCardHelper;
using MongoDB.Driver;
using MongoDB.Repository;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace Mc.Custom.MP.WebSite.Controllers
{
    public class CDGHTDController : BaseController
    {
        private static CDGHTDVisitorRepo _CDGHTDVisitorRepo => RepositoryContainer.Resolve<CDGHTDVisitorRepo>();
        private static CDGHTDPlaySongRecordRepo _PlaySongRecordRepo => RepositoryContainer.Resolve<CDGHTDPlaySongRecordRepo>();
        private static CDGHTDSongConfigRepo _SongConfigRepo => RepositoryContainer.Resolve<CDGHTDSongConfigRepo>();
        private static CDGHTDManageSongOrderRepo _ManageSongOrderRepo => RepositoryContainer.Resolve<CDGHTDManageSongOrderRepo>();

        //首页
        public ActionResult GetVisitors(long mallID)
        {
            ViewBag.MallID = mallID;
            return View();
        }

        public async Task<ActionResult> GetVisitorTableListView(long mallID, string Title, string jsFunc, int pageIndex = 1, int pageSize = 10)
        {
            var filter = CDGHTDVisitorRepo.Filter.Where(d => d.MallID == mallID);
            string phone = Title;
            if (!string.IsNullOrEmpty(Title))
                filter = CDGHTDVisitorRepo.Filter.And(filter, CDGHTDVisitorRepo.Filter.Where(d => d.Phone == phone));
            var res = await _CDGHTDVisitorRepo.GetListAsync(filter, limit: pageSize, skip: (pageIndex - 1) * pageSize);
            var count = await _CDGHTDVisitorRepo.CountAsync(filter);
            var pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)count, jsFunc + "({0})");
            ViewBag.pager = pager;
            return View(res);
        }

        public async Task<ActionResult> GetPlaySongRecord(long mallID)
        {
            ViewBag.MallID = mallID;
            var entity = await _SongConfigRepo.GetAsync(d => d.MallID == mallID);
            if (entity == null)
                ViewBag.SongConfig = new CDGHTDSongConfig();
            else
                ViewBag.SongConfig = entity;
            return View();
        }

        public async Task<ActionResult> GetPlaySongRecordTableListView(long mallID, string Title, string jsFunc, int pageIndex = 1, int pageSize = 10)
        {
            var filter = CDGHTDPlaySongRecordRepo.Filter.Where(d => d.MallID == mallID);
            if (!string.IsNullOrEmpty(Title))
                filter = CDGHTDPlaySongRecordRepo.Filter.And(filter, CDGHTDPlaySongRecordRepo.Filter.Where(d => d.Phone == Title));
            var sortFilter = CDGHTDPlaySongRecordRepo.Sort.Descending(c=>c.CreateTime);
            var res = await _PlaySongRecordRepo.GetListAsync(filter,sort: sortFilter, limit: pageSize, skip: (pageIndex - 1) * pageSize);
            var count = await _PlaySongRecordRepo.CountAsync(filter);
            var pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)count, jsFunc + "({0})");
            ViewBag.pager = pager;
            return View(res);
        }
        #region 管理歌单
        /// <summary>
        /// 管理歌单页面
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public ActionResult GetManageSongOrder(long mallID)
        {
            ViewBag.MallID = mallID;
            return View();
        }
        public async Task<ActionResult> GetManageSongOrderTableListView(long mallID, string Title, string jsFunc, int pageIndex = 1, int pageSize = 10)
        {
            var filter = CDGHTDManageSongOrderRepo.Filter.Where(d => d.MallID == mallID && d.IsDel == false);
            if (!string.IsNullOrEmpty(Title))
                filter = CDGHTDManageSongOrderRepo.Filter.And(filter, CDGHTDManageSongOrderRepo.Filter.Where(d => d.SongID == Title));
            var sort = CDGHTDManageSongOrderRepo.Sort.Ascending(d => d.SongTitle).Descending(d => d.CreateTime);
            var res = await _ManageSongOrderRepo.GetListAsync(filter, sort: sort, limit: pageSize, skip: (pageIndex - 1) * pageSize);
            var count = await _ManageSongOrderRepo.CountAsync(filter);
            var pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)count, jsFunc + "({0})");
            ViewBag.pager = pager;
            return View(res);
        }
        /// <summary>
        ///新增歌曲
        /// </summary>
        /// <param name="config"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<JsonResult> SaveSong(CDGHTDManageSongOrder song)
        {
            var filter = CDGHTDManageSongOrderRepo.Filter.Where(c => c.CouponRuleNo == song.CouponRuleNo && c.CouponID == song.CouponID && c.IsDel == false);
            var entity = await _ManageSongOrderRepo.GetAsync(filter);
            if (entity != null)
            {
                return Json(new { success = false,message= "该券已绑定" });
            }
            else
            {

                song.CreateTime = DateTime.Now;
                song.Creator = Identity.CMSUser.Name;
                song.CreatorID = Identity.CMSUser.ID;
                await _ManageSongOrderRepo.InsertAsync(song);
                //var updateFilter = CDGHTDManageSongOrderRepo.Update
                //    .Set(d => d.UpdateTime, DateTime.Now)
                //    .Set(d => d.UpdatorID, Identity.CMSUser.UpdatorID)
                //    .Set(d => d.CouponID, song.CouponID)
                //    .Set(d => d.CouponName, song.CouponName)
                //    .Set(d => d.CouponRuleNo, song.CouponRuleNo)
                //    .Set(d => d.SongID, song.SongID)
                //    .Set(d => d.SongTitle, song.SongTitle);
                //await _ManageSongOrderRepo.UpdateOneAsync(filter: filter, updateFilter);
            }
            return Json(new { success = true });
        }

        //changeSongStatus
        [HttpPost]
        public async Task<JsonResult> ChangeSongStatus(CDGHTDManageSongOrder song)
        {
            var filter = CDGHTDManageSongOrderRepo.Filter.Where(c => c.ID == song.ID);
            var updateFilter = CDGHTDManageSongOrderRepo.Update.Set(d => d.SongStatus, song.SongStatus);
            await _ManageSongOrderRepo.UpdateOneAsync(filter, updateFilter);
            return Json(new { success = true });
        }
        //SaveSongTitleAndSongID
        [HttpPost]
        public async Task<JsonResult> SaveSongTitleAndSongID(CDGHTDManageSongOrder song)
        {
            var filter = CDGHTDManageSongOrderRepo.Filter.Where(c => c.ID == song.ID);
            var updateFilter = CDGHTDManageSongOrderRepo.Update
                        .Set(d => d.UpdateTime, DateTime.Now)
                        .Set(d => d.UpdatorID, Identity.CMSUser.UpdatorID)
                        .Set(d => d.SongID, song.SongID)
                        .Set(d => d.SongTitle, song.SongTitle);
            await _ManageSongOrderRepo.UpdateOneAsync(filter: filter, updateFilter);
            return Json(new { success = true });
        }
        [HttpPost]
        public async Task<JsonResult> Deletesongorder(long id)
        {
            var filter = CDGHTDManageSongOrderRepo.Filter.Where(c => c.ID == id);
            var updateFilter = CDGHTDManageSongOrderRepo.Update.Set(d => d.IsDel, true);
            await _ManageSongOrderRepo.UpdateOneAsync(filter, updateFilter);
            return Json(new { success = true });
        }

        #endregion
        /// <summary>
        /// 歌曲全局配置
        /// </summary>
        /// <param name="config"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<JsonResult> SaveSongConfig(CDGHTDSongConfig config)
        {
            var filter = CDGHTDSongConfigRepo.Filter.Where(d => d.ID == config.ID);
            var entity = await _SongConfigRepo.GetAsync(c => c.ID == config.ID);
            if (entity == null)
                await _SongConfigRepo.InsertAsync(config);
            else
                await _SongConfigRepo.UpdateOneAsync(filter: filter, config);
            return Json(new { success = true });
        }


    }
}