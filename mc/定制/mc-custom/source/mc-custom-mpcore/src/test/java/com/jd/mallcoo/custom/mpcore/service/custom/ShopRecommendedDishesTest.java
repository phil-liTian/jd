package com.jd.mallcoo.custom.mpcore.service.custom;

import com.fasterxml.jackson.databind.ObjectMapper;
import com.jd.mallcoo.custom.common.exception.BizException;
import com.jd.mallcoo.custom.mp.contract.base.BaseIdRequest;
import com.jd.mallcoo.custom.mp.contract.base.Pager;
import com.jd.mallcoo.custom.mp.contract.dto.zhonghuan.ZhongHuanShopRecommendedDishesDto;
import com.jd.mallcoo.custom.mp.contract.request.zhonghuan.ZhongHuanShopRecommendedDishesSaveRequest;
import com.jd.mallcoo.custom.mpcore.client.mall.MallClient;
import com.jd.mallcoo.custom.mpcore.client.mall.dto.ResponseModel;
import com.jd.mallcoo.custom.mpcore.client.mall.dto.ShopInfoModel;
import com.jd.mallcoo.custom.mpcore.repository.mongo.zhonghuan.ShopRecommendedDishesRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.BaseEntity;
import com.jd.mallcoo.custom.pojo.mongo.custom.zhonghuan.ShopRecommendedDishes;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import org.junit.Before;
import org.junit.Test;
import org.redisson.api.RLock;
import org.redisson.api.RedissonClient;
import org.springframework.dao.DuplicateKeyException;

import java.lang.reflect.Field;
import java.lang.reflect.Proxy;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.Collections;
import java.util.concurrent.TimeUnit;

import static org.junit.Assert.*;

/** 本地替身验证保存分支与契约；不代替真实 Redis/Mongo 联调。 */
public class ShopRecommendedDishesTest {
    private ZHongHuanService service;
    private FakeRepository repository;
    private boolean busy;
    private boolean redisFailure;
    private boolean interrupted;
    private boolean shopFailure;
    private boolean held;
    private int unlocks;
    private String lockKey;

    @Before
    public void setup() throws Exception {
        repository = new FakeRepository();
        service = new ZHongHuanService() {
            @Override
            protected <T extends BaseEntity> void defaualVal(T entity) {
                entity.setUpdateTime(LocalDateTime.now());
                entity.setUpdator("tester");
                if (entity.getId() == 0) entity.setIsDel(false);
            }
        };
        RLock lock = (RLock) Proxy.newProxyInstance(RLock.class.getClassLoader(), new Class[]{RLock.class}, (p, m, args) -> {
            if (m.getName().equals("tryLock")) {
                assertEquals(2, args.length); // 无 leaseTime 的 watchdog 重载
                assertEquals(0L, args[0]);
                assertEquals(TimeUnit.SECONDS, args[1]);
                if (redisFailure) throw new IllegalStateException("redis down");
                if (interrupted) throw new InterruptedException();
                held = !busy;
                return held;
            }
            if (m.getName().equals("isHeldByCurrentThread")) return held;
            if (m.getName().equals("unlock")) { unlocks++; held = false; return null; }
            throw new AssertionError(m.getName());
        });
        RedissonClient redis = (RedissonClient) Proxy.newProxyInstance(RedissonClient.class.getClassLoader(), new Class[]{RedissonClient.class}, (p, m, args) -> {
            lockKey = (String) args[0];
            return lock;
        });
        MallClient mall = (MallClient) Proxy.newProxyInstance(MallClient.class.getClassLoader(), new Class[]{MallClient.class}, (p, m, args) -> {
            assertTrue(held);
            ResponseModel<ShopInfoModel> result = new ResponseModel<>();
            result.setCode(shopFailure ? 0 : 1);
            ShopInfoModel shop = new ShopInfoModel();
            shop.MallID = 10008L; shop.ShopID = 101L; shop.ShopName = "服务端商户名称";
            result.setData(shop);
            return result;
        });
        inject("shopRecommendedDishesRepository", repository);
        inject("redissonClient", redis);
        inject("mallClient", mall);
    }
    private void inject(String name, Object value) throws Exception {
        Field field = ZHongHuanService.class.getDeclaredField(name);
        field.setAccessible(true); field.set(service, value);
    }
    private ZhongHuanShopRecommendedDishesSaveRequest request() {
        var request = new ZhongHuanShopRecommendedDishesSaveRequest();
        request.setMallID(10008L); request.setShopId(101L);
        var dish = new ZhongHuanShopRecommendedDishesDto.Dish();
        dish.setName(" 清蒸鱼 "); dish.setImagePath("sp_mall/dish.png");
        request.setDishes(new ArrayList<>(Collections.singletonList(dish)));
        return request;
    }
    private void rejected(ZhongHuanShopRecommendedDishesSaveRequest request, String message) {
        try { service.saveShopRecommendedDishes(request); fail("must reject"); }
        catch (BizException ex) { assertEquals(message, ex.getMessage()); }
    }
    @Test public void insertGeneratesIdAndUsesServerSnapshot() {
        var result = service.saveShopRecommendedDishes(request()).getData();
        assertEquals(9L, result.getId());
        assertEquals("服务端商户名称", result.getShopName());
        assertEquals("清蒸鱼", result.getDishes().get(0).getName());
        assertEquals("custom:zhonghuan:shopRecommendedDishes:save:10008:101", lockKey);
        assertEquals(1, repository.inserts); assertEquals(1, unlocks);
    }
    @Test public void newNeverUpdatesExistingMerchant() {
        service.saveShopRecommendedDishes(request());
        rejected(request(), "此商户已有推荐菜配置");
        assertEquals(1, repository.inserts); assertEquals(0, repository.updates); assertEquals(2, unlocks);
    }
    @Test public void editKeepsIdAndDishOrder() {
        service.saveShopRecommendedDishes(request());
        var request = request(); request.setId(9L);
        var second = new ZhongHuanShopRecommendedDishesDto.Dish(); second.setName("面"); second.setImagePath("sp_mall/noodle.jpg");
        request.getDishes().add(0, second);
        var result = service.saveShopRecommendedDishes(request).getData();
        assertEquals(9L, result.getId()); assertEquals("面", result.getDishes().get(0).getName());
        assertEquals(1, repository.inserts); assertEquals(1, repository.updates);
    }
    @Test public void editMissingOrAnotherMallDoesNotInsert() {
        var request = request(); request.setId(9L);
        rejected(request, "配置不存在或已删除");
        service.saveShopRecommendedDishes(request());
        request.setMallID(10009L);
        rejected(request, "配置不存在或已删除");
        assertEquals(1, repository.inserts);
    }
    @Test public void cannotChangeShop() {
        service.saveShopRecommendedDishes(request());
        var request = request(); request.setId(9L); request.setShopId(102L);
        rejected(request, "编辑不能更换商户，请删除后重新创建");
        assertEquals(0, repository.updates);
    }
    @Test public void busyDoesNotWriteOrUnlock() {
        busy = true; rejected(request(), "此商户推荐菜正在保存，请稍后重试");
        assertEquals(0, repository.inserts); assertEquals(0, unlocks);
    }
    @Test public void redisFailureDoesNotWrite() {
        redisFailure = true;
        try { service.saveShopRecommendedDishes(request()); fail(); } catch (IllegalStateException expected) { }
        assertEquals(0, repository.inserts); assertEquals(0, unlocks);
    }
    @Test public void interruptRestoresFlagAndDoesNotWrite() {
        interrupted = true;
        try {
            rejected(request(), "保存已中断，请稍后重试"); assertTrue(Thread.currentThread().isInterrupted());
            assertEquals(0, repository.inserts);
        } finally { Thread.interrupted(); }
    }
    @Test public void shopFailureReleasesLockAndDoesNotWrite() {
        shopFailure = true; rejected(request(), "商户信息查询失败，请稍后重试");
        assertEquals(0, repository.inserts); assertEquals(1, unlocks);
    }
    @Test public void duplicateIndexFailureHasBusinessMessage() {
        repository.duplicateKey = true; rejected(request(), "此商户已有推荐菜配置"); assertEquals(1, unlocks);
    }
    @Test public void deletedDuringEditIsNotUpserted() {
        service.saveShopRecommendedDishes(request());
        repository.deletedDuringUpdate = true;
        var request = request(); request.setId(9L);
        rejected(request, "配置不存在或已删除"); assertEquals(1, repository.inserts);
    }
    @Test public void countNameImageAndIdBoundaries() {
        var request = request(); request.setId(0L); rejected(request, "配置ID不正确");
        request.setId(null); request.getDishes().clear(); rejected(request, "请配置1至10道推荐菜");
        request = request(); request.getDishes().get(0).setName("1234567890123456"); rejected(request, "菜名不能为空且不能超过15字");
        request.getDishes().get(0).setName("123456789012345");
        var dish = request.getDishes().get(0);
        request.setDishes(new ArrayList<>(Collections.nCopies(11, dish))); rejected(request, "请配置1至10道推荐菜");
        request.setDishes(new ArrayList<>(Collections.nCopies(10, dish)));
        assertEquals(10, service.saveShopRecommendedDishes(request).getData().getDishes().size());
        request = request(); request.getDishes().get(0).setImagePath("sp_mall/dish.gif"); rejected(request, "请上传PNG/JPG格式的菜品图片");
    }
    @Test public void jsonAndPagerContract() throws Exception {
        ObjectMapper mapper = new ObjectMapper();
        var request = mapper.readValue("{\"MallID\":10008,\"shopId\":101}", ZhongHuanShopRecommendedDishesSaveRequest.class);
        assertNull(request.getId()); assertEquals(Long.valueOf(10008), request.getMallID());
        assertEquals(Long.valueOf(9), mapper.readValue("{\"MallID\":10008,\"Id\":9}", BaseIdRequest.class).getId());
        var dto = service.saveShopRecommendedDishes(request()).getData();
        var json = mapper.valueToTree(new BizResult<>(new Pager<>(1, 20, 1, Collections.singletonList(dto))));
        assertEquals(1, json.path("bizCode").asInt());
        assertEquals(1, json.path("data").path("totalCount").asInt());
        assertEquals("清蒸鱼", json.path("data").path("data").get(0).path("dishes").get(0).path("name").asText());
    }

    private class FakeRepository extends ShopRecommendedDishesRepository {
        ShopRecommendedDishes stored;
        int inserts; int updates;
        boolean duplicateKey; boolean deletedDuringUpdate;
        @Override public ShopRecommendedDishes getByShop(long mallId, long shopId) {
            assertTrue(held);
            return stored != null && stored.getMallid() == mallId && stored.getShopId() == shopId ? stored : null;
        }
        @Override public ShopRecommendedDishes getDetail(long mallId, long id) {
            assertTrue(held);
            return stored != null && stored.getMallid() == mallId && stored.getId() == id ? stored : null;
        }
        @Override public ShopRecommendedDishes saveEntity(ShopRecommendedDishes entity) {
            assertTrue(held);
            if (duplicateKey) throw new DuplicateKeyException("duplicate");
            inserts++; entity.setId(9L); stored = entity; return entity;
        }
        @Override public ShopRecommendedDishes updateDishes(ShopRecommendedDishes entity) {
            assertTrue(held); updates++;
            return deletedDuringUpdate ? null : entity;
        }
    }
}
