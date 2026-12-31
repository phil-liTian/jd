using Mc.Settlement.Entity;
using Mc.Settlement.MQ.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mc.Settlement.Business.MQPub
{
    public abstract class Base_BusinessUsePub
    {
        protected Base_BusinessUsePub nextPub;
        public void SetNextPub(Base_BusinessUsePub nextPub)
        {
            this.nextPub = nextPub;
        }
        public void Send(Occupy_ONS onsmodel,BusinessUseDetail businessUseDetail)
        {
            Pub(onsmodel, businessUseDetail);
            if(nextPub != null)
            {
                nextPub.Send(onsmodel,businessUseDetail);
            }
        }
        protected abstract void Pub(Occupy_ONS onsmodel,BusinessUseDetail businessUseDetail);
    }
}
