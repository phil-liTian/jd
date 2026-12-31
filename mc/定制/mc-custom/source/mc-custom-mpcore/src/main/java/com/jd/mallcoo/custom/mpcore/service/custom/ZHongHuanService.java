package com.jd.mallcoo.custom.mpcore.service.custom;

import com.jd.mallcoo.custom.common.enums.th.NationalCoupon.PaymentMethodEnum;
import com.jd.mallcoo.custom.common.exception.BizException;
import com.jd.mallcoo.custom.common.utils.ModelConverterUtil;
import com.jd.mallcoo.custom.mp.contract.base.BaseIdRequest;
import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import com.jd.mallcoo.custom.mp.contract.base.OperateLogDto;
import com.jd.mallcoo.custom.mp.contract.dto.tianhuan.nationalCoupon.ExchangeRecordDto;
import com.jd.mallcoo.custom.mp.contract.dto.zhonghuan.ReserveOrderDto;
import com.jd.mallcoo.custom.mp.contract.dto.zhonghuan.ReserveParkingSpaceConfigDto;
import com.jd.mallcoo.custom.mp.contract.request.zhonghuan.ReserveOrderRequest;
import com.jd.mallcoo.custom.mp.contract.request.zhonghuan.UpdateReserveParkingSpaceConfigRequest;
import com.jd.mallcoo.custom.mpcore.repository.mongo.zhonghuan.ReserveOrderRepository;
import com.jd.mallcoo.custom.mpcore.repository.mongo.zhonghuan.ReserveParkingSpaceConfigRepository;
import com.jd.mallcoo.custom.mpcore.service.ServiceBase;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.zhonghuan.ReserveOrder;
import com.jd.mallcoo.custom.pojo.mongo.custom.zhonghuan.ReserveParkingSpaceConfig;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.stereotype.Service;

import java.util.List;
import java.util.ArrayList;
import java.util.Locale;
import java.util.concurrent.TimeUnit;
import com.jd.mallcoo.custom.mp.contract.base.Pager;
import com.jd.mallcoo.custom.mp.contract.dto.zhonghuan.ZhongHuanShopRecommendedDishesDto;
import com.jd.mallcoo.custom.mp.contract.request.zhonghuan.ZhongHuanShopRecommendedDishesPageRequest;
import com.jd.mallcoo.custom.mp.contract.request.zhonghuan.ZhongHuanShopRecommendedDishesSaveRequest;
import com.jd.mallcoo.custom.mp.contract.request.zhonghuan.ZhongHuanShopRecommendedDishesShopRequest;
import com.jd.mallcoo.custom.mpcore.repository.mongo.zhonghuan.ShopRecommendedDishesRepository;
import com.jd.mallcoo.custom.mpcore.client.mall.MallClient;
import com.jd.mallcoo.custom.mpcore.client.mall.dto.GetShopInfoRequest;
import com.jd.mallcoo.custom.pojo.mongo.custom.zhonghuan.ShopRecommendedDishes;
import org.redisson.api.RLock;
import org.redisson.api.RedissonClient;
import org.springframework.dao.DuplicateKeyException;
import java.util.regex.Pattern;

/**
 * @author liuxiaoqing45
 * @date 2025/11/11
 */
@Service
public class ZHongHuanService extends ServiceBase {
    @Autowired
    private ReserveParkingSpaceConfigRepository reserveParkingSpaceConfigRepository;

    @Autowired
    private ReserveOrderRepository reserveOrderRepository;

    /**
     *获取配置
     * @return 返回配置信息
     */
    public BizResult<ReserveParkingSpaceConfigDto> getReserveParkingSpaceConfig(BaseMallIDRequest request){
        var  config=reserveParkingSpaceConfigRepository.getConfig(request.getMallID());
        if(config==null){
            return new BizResult<>(new ReserveParkingSpaceConfigDto());
        }
        return new BizResult<>(ModelConverterUtil.toVo(config,ReserveParkingSpaceConfigDto.class));
    }

    /**
     * 更新信息
     * @return
     */
    public BizResult<ReserveParkingSpaceConfigDto> updateReserveParkingSpaceConfig(UpdateReserveParkingSpaceConfigRequest request){
        ReserveParkingSpaceConfig newConfig=ModelConverterUtil.toVo(request,ReserveParkingSpaceConfig.class);
        newConfig.setMallid(request.getMallID());
        defaualVal(newConfig);
        var  config=reserveParkingSpaceConfigRepository.getConfig(request.getMallID());
        if(config==null){
            config=reserveParkingSpaceConfigRepository.saveEntity(newConfig);
        }else{
            config=reserveParkingSpaceConfigRepository.updateConfig(newConfig);
        }
        return new BizResult<>(ModelConverterUtil.toVo(config,ReserveParkingSpaceConfigDto.class));
    }

    /**
     * 获取订单
     * @return
     */
    public BizResult getReserveOrderList(ReserveOrderRequest request){
        Criteria criteria = Criteria.where(DBConsts.MAll_ID)
                .is(request.getMallID());
        if(!StringUtils.isEmpty(request.getCardNo())){
            criteria = criteria.and("CardNo").is(request.getCardNo());
        }
        if(!StringUtils.isEmpty(request.getPlateNo())){
            criteria = criteria.and("PlateNo").is(request.getPlateNo());
        }
        if(!StringUtils.isEmpty(request.getMobile())){
            criteria = criteria.and("Mobile").is(request.getMobile());
        }
        if(request.getStatus()!=null){
            criteria = criteria.and("Status").is(request.getStatus());
        }else{
            criteria = criteria.and("Status").gt(-1);
        }
        if (request.getTimeStart() != null&&request.getTimeEnd() != null) {
            criteria=criteria.and(DBConsts.CREATE_TIME).gte(request.getTimeStart()).lt(request.getTimeEnd());
        }else if(request.getTimeStart() != null){
            criteria=criteria.and(DBConsts.CREATE_TIME).gte(request.getTimeStart());
        }else if(request.getTimeEnd() != null){
            criteria=criteria.and(DBConsts.CREATE_TIME).lt(request.getTimeEnd());
        }
        var result = reserveOrderRepository.getPage(request.getPageIndex(),request.getPageSize(),
                criteria, ReserveOrderDto.class, DBConsts.ID);
        return new BizResult<>(result);
    }

    /**
     * 获取兑换日志
     * @param request 入参
     * @return 返回值
     */
    public BizResult<List<OperateLogDto>> getReserveOrderLogs(BaseIdRequest request)
    {
        var record = reserveOrderRepository.queryById(request.getId());
        if (record == null) {
            throw new BizException(0, "订单不存在");
        }
        return new BizResult<>(ModelConverterUtil.toVos(record.getLogs(), OperateLogDto.class)) ;
    }

    @Autowired
    private ShopRecommendedDishesRepository shopRecommendedDishesRepository;
    @Autowired
    private MallClient mallClient;
    @Autowired
    private RedissonClient redissonClient;

    private void validateDishesMall(Long mallId) {
        if (mallId == null || mallId <= 0) throw new BizException(0, "商场不能为空");
    }

    private ZhongHuanShopRecommendedDishesDto dishesDto(ShopRecommendedDishes entity) {
        return ModelConverterUtil.toVo(entity, ZhongHuanShopRecommendedDishesDto.class);
    }

    public BizResult<Pager<ZhongHuanShopRecommendedDishesDto>> getShopRecommendedDishesPageList(
            ZhongHuanShopRecommendedDishesPageRequest request) {
        validateDishesMall(request.getMallID());
        if (request.getPageIndex() < 1 || request.getPageSize() < 1) throw new BizException(0, "分页参数不正确");
        Criteria criteria = Criteria.where("MallID").is(request.getMallID()).and("IsDel").is(false);
        if (StringUtils.isNotBlank(request.getKeyword())) {
            String keyword = request.getKeyword().trim();
            Pattern pattern = Pattern.compile(Pattern.quote(keyword));
            List<Criteria> matches = new ArrayList<>();
            matches.add(Criteria.where("ShopName").regex(pattern));
            matches.add(Criteria.where("Dishes.Name").regex(pattern));
            if (keyword.matches("[0-9]+")) {
                try { matches.add(Criteria.where("ShopID").is(Long.parseLong(keyword))); }
                catch (NumberFormatException ignored) { /* 超出 ID 范围时仍按名称查询。 */ }
            }
            criteria.orOperator(matches.toArray(new Criteria[0]));
        }
        return new BizResult<>(shopRecommendedDishesRepository.getPage(request.getPageIndex(),
                request.getPageSize(), criteria, ZhongHuanShopRecommendedDishesDto.class));
    }

    public BizResult<ZhongHuanShopRecommendedDishesDto> getShopRecommendedDishesDetail(BaseIdRequest request) {
        validateDishesMall(request.getMallID());
        if (request.getId() <= 0) throw new BizException(0, "配置ID不正确");
        var entity = shopRecommendedDishesRepository.getDetail(request.getMallID(), request.getId());
        if (entity == null) throw new BizException(0, "配置不存在或已删除");
        return new BizResult<>(dishesDto(entity));
    }

    public BizResult<Boolean> checkShopRecommendedDishes(ZhongHuanShopRecommendedDishesShopRequest request) {
        validateDishesMall(request.getMallID());
        if (request.getShopId() <= 0) throw new BizException(0, "请选择商户");
        return new BizResult<>(shopRecommendedDishesRepository.getByShop(request.getMallID(), request.getShopId()) != null);
    }

    public BizResult<ZhongHuanShopRecommendedDishesDto> saveShopRecommendedDishes(
            ZhongHuanShopRecommendedDishesSaveRequest request) {
        validateDishesMall(request.getMallID());
        if (request.getShopId() <= 0) throw new BizException(0, "请选择商户");
        if (request.getId() != null && request.getId() <= 0) throw new BizException(0, "配置ID不正确");
        if (request.getDishes() == null || request.getDishes().isEmpty() || request.getDishes().size() > 10)
            throw new BizException(0, "请配置1至10道推荐菜");
        List<ShopRecommendedDishes.Dish> dishes = new ArrayList<>();
        for (var item : request.getDishes()) {
            if (item == null || StringUtils.isBlank(item.getName()) || item.getName().trim().length() > 15)
                throw new BizException(0, "菜名不能为空且不能超过15字");
            String path = item.getImagePath() == null ? "" : item.getImagePath().trim();
            if (!path.toLowerCase(Locale.ROOT).matches(".+\\.(png|jpe?g)"))
                throw new BizException(0, "请上传PNG/JPG格式的菜品图片");
            var dish = new ShopRecommendedDishes.Dish();
            dish.setName(item.getName().trim());
            dish.setImagePath(path);
            dishes.add(dish);
        }
        RLock lock = redissonClient.getLock("custom:zhonghuan:shopRecommendedDishes:save:"
                + request.getMallID() + ":" + request.getShopId());
        boolean acquired = false;
        try {
            acquired = lock.tryLock(0, TimeUnit.SECONDS);
            if (!acquired) throw new BizException(0, "此商户推荐菜正在保存，请稍后重试");
            ShopRecommendedDishes entity;
            if (request.getId() == null) {
                entity = new ShopRecommendedDishes();
                entity.setMallid(request.getMallID());
                entity.setShopId(request.getShopId());
            } else {
                entity = shopRecommendedDishesRepository.getDetail(request.getMallID(), request.getId());
                if (entity == null) throw new BizException(0, "配置不存在或已删除");
                if (entity.getShopId() != request.getShopId()) throw new BizException(0, "编辑不能更换商户，请删除后重新创建");
            }
            var duplicate = shopRecommendedDishesRepository.getByShop(request.getMallID(), request.getShopId());
            if (duplicate != null && (request.getId() == null || duplicate.getId() != request.getId()))
                throw new BizException(0, "此商户已有推荐菜配置");
            GetShopInfoRequest shopRequest = new GetShopInfoRequest();
            shopRequest.MallID = request.getMallID();
            shopRequest.ShopID = request.getShopId();
            shopRequest.IsIgoredStatus = true;
            shopRequest.ShelfOff = 2;
            var shopResult = mallClient.GetShopInfo(shopRequest);
            if (shopResult == null || !Integer.valueOf(1).equals(shopResult.getCode()) || shopResult.getData() == null)
                throw new BizException(0, "商户信息查询失败，请稍后重试");
            var shop = shopResult.getData();
            if (shop.MallID != request.getMallID() || shop.ShopID != request.getShopId() || StringUtils.isBlank(shop.ShopName))
                throw new BizException(0, "商户不存在或不属于当前商场");
            entity.setShopName(shop.ShopName);
            entity.setDishes(dishes);
            defaualVal(entity);
            entity = request.getId() == null ? shopRecommendedDishesRepository.saveEntity(entity)
                    : shopRecommendedDishesRepository.updateDishes(entity);
            if (entity == null) throw new BizException(0, "配置不存在或已删除");
            return new BizResult<>(dishesDto(entity));
        } catch (InterruptedException ex) {
            Thread.currentThread().interrupt();
            throw new BizException(0, "保存已中断，请稍后重试");
        } catch (DuplicateKeyException ex) {
            throw new BizException(0, "此商户已有推荐菜配置");
        } finally {
            if (acquired) {
                try { if (lock.isHeldByCurrentThread()) lock.unlock(); }
                catch (RuntimeException ex) { logger.error("推荐菜保存锁释放失败", ex); }
            }
        }
    }

    public BizResult<Boolean> deleteShopRecommendedDishes(BaseIdRequest request) {
        validateDishesMall(request.getMallID());
        if (request.getId() <= 0) throw new BizException(0, "配置ID不正确");
        var entity = new ShopRecommendedDishes();
        entity.setId(request.getId());
        entity.setMallid(request.getMallID());
        defaualVal(entity);
        if (!shopRecommendedDishesRepository.deleteByMallAndId(entity)) throw new BizException(0, "配置不存在或已删除");
        return new BizResult<>(true);
    }
}
