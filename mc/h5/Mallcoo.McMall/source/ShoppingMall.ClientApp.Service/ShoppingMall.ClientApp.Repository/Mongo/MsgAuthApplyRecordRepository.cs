using Mallcoo.Lib.Enum;
using MongoDB.Driver;
using ShoppingMall.Entity;
using ShoppingMall.Enum;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.Repository
{
    public class MsgAuthApplyRecordRepository : ShoppingMallBaseRepository_Mongo<MsgAuthApplyRecord, long>
    {
        public void InsertRecord(long mallId,long uid,long targetId, SubscribeMsgNodeType subscribeMsgNodeType,string authApplyId) {
            if (string.IsNullOrEmpty(authApplyId)) return;
           var record= new MsgAuthApplyRecord();
            record.MallId = mallId;
            record.UID = uid;
            record.SubscribeMsgNode = subscribeMsgNodeType;
            record.TargetId = targetId;
            record.AuthApplyId = authApplyId;
            this.Insert(record);
        }

        public void UpdateRecode(long mallId, long uid, long targetId, SubscribeMsgNodeType subscribeMsgNodeType,Status status=Status.Deleted) {
            this.UpdateOne(x => x.MallId == mallId && x.UID == uid && x.TargetId == targetId && x.SubscribeMsgNode == subscribeMsgNodeType,
                t=>t.Set(x=>x.Status,status).Set(x=>x.UpdateTime,DateTime.Now));
        }
    }
}
