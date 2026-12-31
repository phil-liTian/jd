using Mc.ClientUser.Business.BonusTacticCenter;
using Mc.ClientUser.Entity;
using Mc.ClientUser.Entity.CRMSync;
using Mc.ClientUser.Enum;
using Mc.ClientUser.Service.ContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Mc.ClientUser.Business.MemberOpenCenter
{
    public class MemberOpenInstance
    {
      
        private int MaxLength = 100;
        private List<AddMember> AddMemberList { get; set; }
        private Queue<AddMember> AddMemberListWork { get; set; }

        private Object lockMember = new Object();

        public string ID { get; set; }

        /// <summary>
        /// 线程等待通知对象
        /// </summary>
        private AutoResetEvent WorkRest;

        public MemberOpenInstance()
        {
            WorkRest = new AutoResetEvent(false);
            AddMemberList = new List<AddMember>();
            AddMemberListWork = new Queue<AddMember>();
        }

        public bool AddMemberData(AddMember item)
        {
            lock (lockMember)
            {
                if (AddMemberList != null && AddMemberList.Count() < MaxLength)
                {
                    AddMemberList.Add(item);
                    WorkRest.Set();
                    return true;
                }
                else
                {
                    WorkRest.Set();
                    return false;
                }
            }
        }

        public void DoWork()
        {
            lock (lockMember)
            {
                foreach (var pt in AddMemberList)
                {
                    AddMemberListWork.Enqueue(pt);
                }
                AddMemberList.Clear();
            }
            while (AddMemberList.Count() > 0)
            {
                
            }
        }
    }
}
