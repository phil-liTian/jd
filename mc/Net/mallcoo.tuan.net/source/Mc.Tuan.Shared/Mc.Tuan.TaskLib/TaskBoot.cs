using Mc.Tuan.Util;
using Microsoft.Extensions.DependencyInjection;

namespace Mc.Tuan.TaskLib
{
    public class TaskBoot
    {
        TaskCenter _taskCenter = null;
        public void Start()
        {
            string mqAndMongoTaskStorage = "Mc.Tuan.TaskLib.Storage.MongoTaskStorage,Mc.Tuan.TaskLib.Storage";
            _taskCenter = GlobalAppContext.ServiceProvider.GetRequiredService<TaskCenter>();
            _taskCenter.Register(new TaskTimerConfig
            {
                Key = TaskConstant.DeliveryCouponTaskKey,
                RetryInterval = 5,
                Expire = 60000
            }, new TaskStorageConfig
            {
                Key = TaskConstant.DeliveryCouponTaskKey,
                StorageType = mqAndMongoTaskStorage,
                Isolated = true,
                Durable = true,
            });

            _taskCenter.Register(new TaskTimerConfig
            {
                Key = TaskConstant.BatchDeliveryCouponTaskKey,
                RetryInterval = 50,
                Expire = 60000
            }, new TaskStorageConfig
            {
                Key = TaskConstant.BatchDeliveryCouponTaskKey,
                StorageType = mqAndMongoTaskStorage,
                Isolated = true,
                Durable = true,
            });

            _taskCenter.Register(new TaskTimerConfig
            {
                Key = TaskConstant.PayCallbackTaskKey,
                RetryInterval = 10,
            }, new TaskStorageConfig
            {
                Key = TaskConstant.PayCallbackTaskKey,
                StorageType = mqAndMongoTaskStorage
            });
            _taskCenter.Register(new TaskTimerConfig
            {
                Key = TaskConstant.UnFreezeCouponTaskKey,
                RetryInterval = 1,
                Delay = 1,
                Expire = 5
            }, new TaskStorageConfig
            {
                Key = TaskConstant.UnFreezeCouponTaskKey,
                StorageType = mqAndMongoTaskStorage
            });
            _taskCenter.Register(new TaskTimerConfig
            {
                Key = TaskConstant.FreezeCouponTaskKey,
                RetryInterval = 1,
                Delay = 1,
                Expire = 5
            }, new TaskStorageConfig
            {
                Key = TaskConstant.FreezeCouponTaskKey,
                StorageType = mqAndMongoTaskStorage
            });
            _taskCenter.Register(new TaskTimerConfig
            {
                Key = TaskConstant.DeleteCouponTaskKey,
                RetryInterval = 60,
                Expire = 3600,
            },
            new TaskStorageConfig
            {
                Key = TaskConstant.DeleteCouponTaskKey,
                StorageType = mqAndMongoTaskStorage
            });
            _taskCenter.Register(new TaskTimerConfig
            {
                Key = TaskConstant.SystemRefundTaskKey,
                RetryInterval = 1,
                Expire = 600,
            },
            new TaskStorageConfig
            {
                Key = TaskConstant.SystemRefundTaskKey,
                StorageType = mqAndMongoTaskStorage
            });
            _taskCenter.Register(new TaskTimerConfig
            {
                Key = TaskConstant.RollbackStockTaskKey,
                RetryInterval = 10,
                Expire = 600,
            },
            new TaskStorageConfig
            {
                Key = TaskConstant.RollbackStockTaskKey,
                StorageType = mqAndMongoTaskStorage
            });
            _taskCenter.Register(new TaskTimerConfig
            {
                Key = TaskConstant.RollbackUserBuyCountTaskKey,
                RetryInterval = 10,
                Expire = 600,
            },
            new TaskStorageConfig
            {
                Key = TaskConstant.RollbackUserBuyCountTaskKey,
                StorageType = mqAndMongoTaskStorage
            });
            _taskCenter.Register(new TaskTimerConfig
            {
                Key = TaskConstant.ExpireOrderTaskKey,
                Delay = 60 * 15,//15分钟
                RetryInterval = 30,
            },
            new TaskStorageConfig
            {
                Key = TaskConstant.ExpireOrderTaskKey,
                StorageType = mqAndMongoTaskStorage,
                Isolated = true,
            });
            _taskCenter.Register(new TaskTimerConfig
            {
                Key = TaskConstant.ExpireFlushOrderTaskKey,
                Delay = 60 * 3,//3分钟
                RetryInterval = 30,
            },
            new TaskStorageConfig
            {
                Key = TaskConstant.ExpireFlushOrderTaskKey,
                StorageType = mqAndMongoTaskStorage,
                Isolated = true,
            });
            _taskCenter.Register(new TaskTimerConfig
            {
                Key = TaskConstant.CouponExpiredRefundTaskKey,
                Expire = 60 * 60,//60分钟
                RetryInterval = 30,
                Delay = 5,
            },
            new TaskStorageConfig
            {
                Key = TaskConstant.CouponExpiredRefundTaskKey,
                StorageType = mqAndMongoTaskStorage,
            });

            _taskCenter.Register(new TaskTimerConfig
            {
                Key = TaskConstant.AutomatemarketTaskKey,
                RetryInterval = 5,
                Expire = 60 * 3
            }, new TaskStorageConfig
            {
                Key = TaskConstant.AutomatemarketTaskKey,
                StorageType = mqAndMongoTaskStorage,
                Isolated = true
            });

            _taskCenter.Register(new TaskTimerConfig
            {
                Key = TaskConstant.RefundFreezeCouponTaskKey,
                RetryInterval = 3,
                Expire = 60 * 3
            }, new TaskStorageConfig
            {
                Key = TaskConstant.RefundFreezeCouponTaskKey,
                StorageType = mqAndMongoTaskStorage,
                Isolated = true
            });

            _taskCenter.Register(new TaskTimerConfig
            {
                Key = TaskConstant.ExpireFoundGroupTaskKey,
                RetryInterval = 5
            }, new TaskStorageConfig
            {
                Key = TaskConstant.ExpireFoundGroupTaskKey,
                StorageType = mqAndMongoTaskStorage,
                Isolated = true
            });
            _taskCenter.Register(new TaskTimerConfig
            {
                Key = TaskConstant.OfferedGroupSucceedTaskKey,
                RetryInterval = 5,
                Expire = 60 * 15
            }, new TaskStorageConfig
            {
                Key = TaskConstant.OfferedGroupSucceedTaskKey,
                StorageType = mqAndMongoTaskStorage,
                Isolated = true
            });

            _taskCenter.Register(new TaskTimerConfig
            {
                Key = TaskConstant.RollbackOfferedNumberTaskKey,
                RetryInterval = 5,
                Expire = 600,
                Delay = 2
            },
           new TaskStorageConfig
           {
               Key = TaskConstant.RollbackOfferedNumberTaskKey,
               StorageType = mqAndMongoTaskStorage
           });

            _taskCenter.Register(new TaskTimerConfig
            {
                Key = TaskConstant.EnoughPeopleToFoundGroupTaskKey,
                RetryInterval = 10,
                Expire = 60 * 60,
                Delay = 2
            },
          new TaskStorageConfig
          {
              Key = TaskConstant.EnoughPeopleToFoundGroupTaskKey,
              StorageType = mqAndMongoTaskStorage,
              Isolated = true
          });

            _taskCenter.Register(new TaskTimerConfig
            {
                Key = TaskConstant.ClosedOrderAtOnceTaskKey,
                RetryInterval = 10,
            },
           new TaskStorageConfig
           {
               Key = TaskConstant.ClosedOrderAtOnceTaskKey,
               StorageType = mqAndMongoTaskStorage,
               Isolated = true,
           });
            _taskCenter.Register(new TaskTimerConfig
            {
                Key = TaskConstant.ReturnScoreTaskKey,
                RetryInterval = 10,
                Expire = 60000,
            },
          new TaskStorageConfig
          {
              Key = TaskConstant.ReturnScoreTaskKey,
              StorageType = mqAndMongoTaskStorage
          });
            _taskCenter.Register(new TaskTimerConfig
            {
                Key = TaskConstant.DeductScoreTaskKey,
                RetryInterval = 1,
                Delay = 1,
                Expire = 60 * 60
            }, new TaskStorageConfig
            {
                Key = TaskConstant.DeductScoreTaskKey,
                StorageType = mqAndMongoTaskStorage,
                Isolated = true,
            });

            _taskCenter.Register(new TaskTimerConfig
            {
                Key = TaskConstant.OfferedGroupFailTaskKey,
                RetryInterval = 2,
                Expire = 600,
            },
           new TaskStorageConfig
           {
               Key = TaskConstant.OfferedGroupFailTaskKey,
               StorageType = mqAndMongoTaskStorage
           });

            _taskCenter.Register(new TaskTimerConfig
            {
                Key = TaskConstant.GroupResultMessageTaskKey,
                RetryInterval = 2,
                Expire = 600,
                Delay = 5
            },
          new TaskStorageConfig
          {
              Key = TaskConstant.GroupResultMessageTaskKey,
              StorageType = mqAndMongoTaskStorage
          });
            _taskCenter.Register(new TaskTimerConfig
            {
                Key = TaskConstant.ReturnCouponStockTaskKey,
                Delay = 20 * 60,//15分钟
                RetryInterval = 10,
            },
            new TaskStorageConfig
            {
                Key = TaskConstant.ReturnCouponStockTaskKey,
                StorageType = mqAndMongoTaskStorage,
            });

            _taskCenter.Register(new TaskTimerConfig
            {
                Key = TaskConstant.RollbackActivityBuyCountTaskKey,
                RetryInterval = 10,
                Expire = 600,
            },
           new TaskStorageConfig
           {
               Key = TaskConstant.RollbackActivityBuyCountTaskKey,
               StorageType = mqAndMongoTaskStorage
           });

            _taskCenter.Register(new TaskTimerConfig
            {
                Key = TaskConstant.AddUserExtraBuyChanceTaskKey,
                RetryInterval = 10,
                Expire = 3600,
                Delay = 3
            },
         new TaskStorageConfig
         {
             Key = TaskConstant.AddUserExtraBuyChanceTaskKey,
             StorageType = mqAndMongoTaskStorage,
             Isolated = true,
         });

            _taskCenter.Register(new TaskTimerConfig
            {
                Key = TaskConstant.RollbackActivityOrderTaskKey,
                RetryInterval = 10,
                Expire = 3600,
                Delay = 3
            },
       new TaskStorageConfig
       {
           Key = TaskConstant.RollbackActivityOrderTaskKey,
           StorageType = mqAndMongoTaskStorage,
           Isolated = true,
       });

            _taskCenter.Register(new TaskTimerConfig
            {
                Key = TaskConstant.CouponDeliveryStatusTaskKey,
                RetryInterval = 5,
                Expire = 36000,
                Delay = 5
            }, new TaskStorageConfig
            {
                Key = TaskConstant.CouponDeliveryStatusTaskKey,
                StorageType = mqAndMongoTaskStorage,
                Isolated = true,
                Durable = true,
            });

            _taskCenter.Register(new TaskTimerConfig
            {
                Key = TaskConstant.RollbackCyclicBuyCountTaskKey,
                RetryInterval = 10,
                Expire = 600,
            },
           new TaskStorageConfig
           {
               Key = TaskConstant.RollbackCyclicBuyCountTaskKey,
               StorageType = mqAndMongoTaskStorage
           });

            _taskCenter.Register(new TaskTimerConfig
            {
                Key = TaskConstant.OrderSendCouponStatusTaskKey,
                RetryInterval = 10,
                Expire = 36000,
                Delay = 5
            },
            new TaskStorageConfig
            {
                Key = TaskConstant.OrderSendCouponStatusTaskKey,
                StorageType = mqAndMongoTaskStorage,
                Isolated = true,
                Durable = true,
            });

            //订单分账任务
            _taskCenter.Register(new TaskTimerConfig
            {
                Key = TaskConstant.OrderShareProfitTaskKey,
                RetryInterval = 30,
            },
            new TaskStorageConfig
            {
                Key = TaskConstant.OrderShareProfitTaskKey,
                StorageType = mqAndMongoTaskStorage,
                Isolated = true,
                Durable = true,
            });
            //券全部使用分账任务
            _taskCenter.Register(new TaskTimerConfig
            {
                Key = TaskConstant.CouponAllUseddOrderShareTaskKey,
                RetryInterval = 60*10,
            },
            new TaskStorageConfig
            {
                Key = TaskConstant.CouponAllUseddOrderShareTaskKey,
                StorageType = mqAndMongoTaskStorage,
                Isolated = true,
                Durable = true,
            });

            _taskCenter.Register(new TaskTimerConfig
            {
                Key = TaskConstant.OrderShareDetailCouponStatusTaskKey,
                RetryInterval = 30
            }, new TaskStorageConfig
            {
                Key = TaskConstant.OrderShareDetailCouponStatusTaskKey,
                StorageType = mqAndMongoTaskStorage,
                Isolated = true,
                Durable = true,
            });

            //订单分账退款任务
            _taskCenter.Register(new TaskTimerConfig
            {
                Key = TaskConstant.OrderShareRefundHandleTaskKey,
                RetryInterval = 3600
            }, new TaskStorageConfig
            {
                Key = TaskConstant.OrderShareRefundHandleTaskKey,
                StorageType = mqAndMongoTaskStorage,
                Isolated = true,
                Durable = true,
            });
        }

        public void Stop()
        {
            if (_taskCenter != null)
                _taskCenter.Dispose();
        }
    }
}
