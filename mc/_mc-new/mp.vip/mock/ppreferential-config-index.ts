import { MockMethod } from 'vite-plugin-mock';

export default [
    {
        url: '/api-mock/vip/PpreferentialConfig/IndexView',
        method: 'post',
        response: ({ body }) => {
            const pageIndex = body.pageIndex || 1;
            const pageSize = body.pageSize || 10;
            
            // 模拟分页数据
            const allData = [
                {
                    mallID: 10296,
                    typeName: '积分抵现',
                    rightName: '积分抵现',
                    rightTypeName: '抵现',
                    orderRecord: 1,
                    status: 1,
                    statusName: '启用',
                    href: '/a/vip/PpreferentialConfig/CouponDeduction?mallID=10296&type=1'
                },
                {
                    mallID: 10296,
                    typeName: '优惠券',
                    rightName: '优惠券抵扣',
                    rightTypeName: '抵扣',
                    orderRecord: 2,
                    status: 1,
                    statusName: '启用',
                    href: '/a/vip/PpreferentialConfig/CouponDeduction?mallID=10296&type=2'
                },
                {
                    mallID: 10296,
                    typeName: '满减',
                    rightName: '满额减',
                    rightTypeName: '立减',
                    orderRecord: 3,
                    status: 0,
                    statusName: '禁用',
                    href: '/a/vip/PpreferentialConfig/CouponDeduction?mallID=10296&type=3'
                }
            ];
            
            // 计算分页
            const startIndex = (pageIndex - 1) * pageSize;
            const endIndex = startIndex + pageSize;
            const pageData = allData.slice(startIndex, endIndex);
            
            return {
                code: 0,
                message: 'success',
                success: true,
                d: {
                    isHasData: true,
                    isHasEdit: true,
                    mess: '',
                    data: pageData,
                    totalCount: allData.length,
                    page: pageIndex,
                    pageSize: pageSize
                }
            };
        }
    },
    {
        url: '/api-mock/vip/PpreferentialConfig/SetDiscountSet',
        method: 'post',
        response: () => {
            return {
                code: 1,
                message: 'success',
                success: true,
                err: ''
            };
        }
    },
    {
        url: '/api-mock/vip/PpreferentialConfig/GetCouponConfig',
        method: 'post',
        response: ({ body }) => {
            const mallID = body.mallID || 10296;
            
            // 模拟优惠券配置数据
            return {
                code: 1,
                message: 'success',
                success: true,
                data: {
                    ID: 1,
                    MallID: mallID,
                    CouponType: 1,
                    CouponLimitType: 2,
                    CouponUseNumber: 0,
                    CouponUseNumberEverytime: 3,
                    IsIntellegent: false,
                    CreateTime: '2024-01-01 10:00:00',
                    UpdateTime: '2024-01-15 15:30:00'
                }
            };
        }
    },
    {
        url: '/api-mock/vip/PpreferentialConfig/EditCouponRightsSet',
        method: 'post',
        response: ({ body }) => {
            const { mallID, CouponType, CouponLimitType, CouponUseNumber, CouponUseNumberEverytime, IsIntellegent } = body;
            
            // 模拟保存优惠券配置
            return {
                code: 1,
                message: '配置保存成功',
                success: true,
                err: ''
            };
        }
    }
] as MockMethod[];