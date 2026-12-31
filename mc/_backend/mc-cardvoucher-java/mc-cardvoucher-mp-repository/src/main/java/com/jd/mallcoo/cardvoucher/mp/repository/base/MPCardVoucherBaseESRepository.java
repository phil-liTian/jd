//package com.jd.mallcoo.cardvoucher.mp.repository.base;
//
//import org.springframework.beans.factory.annotation.Autowired;
//import org.springframework.beans.factory.annotation.Qualifier;
//import org.springframework.data.domain.Page;
//import org.springframework.data.domain.Pageable;
//import org.springframework.data.elasticsearch.core.RefreshPolicy;
//import org.springframework.data.elasticsearch.repository.ElasticsearchRepository;
//import org.springframework.data.repository.NoRepositoryBean;
//
//import java.util.Optional;
//
///**
// * 卡券ES基础仓储基类 - 专为 MP 模块设计
// * 避免依赖 mc-cardvoucher-repository 模块中的配置
// *
// * @param <TEntity> 实体类型
// * @param <TKey> 主键类型
// */
//@NoRepositoryBean
//public class MPCardVoucherBaseESRepository<TEntity, TKey> implements ElasticsearchRepository<TEntity, TKey> {
//    @Override
//    public Page<TEntity> searchSimilar(TEntity entity, String[] fields, Pageable pageable) {
//        return null;
//    }
//
//    @Override
//    public <S extends TEntity> S save(S entity, RefreshPolicy refreshPolicy) {
//        return null;
//    }
//
//    @Override
//    public <S extends TEntity> Iterable<S> saveAll(Iterable<S> entities, RefreshPolicy refreshPolicy) {
//        return null;
//    }
//
//    @Override
//    public void deleteById(TKey tKey, RefreshPolicy refreshPolicy) {
//
//    }
//
//    @Override
//    public void delete(TEntity entity, RefreshPolicy refreshPolicy) {
//
//    }
//
//    @Override
//    public void deleteAllById(Iterable<? extends TKey> tKeys, RefreshPolicy refreshPolicy) {
//
//    }
//
//    @Override
//    public void deleteAll(Iterable<? extends TEntity> entities, RefreshPolicy refreshPolicy) {
//
//    }
//
//    @Override
//    public void deleteAll(RefreshPolicy refreshPolicy) {
//
//    }
//
//    @Override
//    public <S extends TEntity> S save(S entity) {
//        return null;
//    }
//
//    @Override
//    public <S extends TEntity> Iterable<S> saveAll(Iterable<S> entities) {
//        return null;
//    }
//
//    @Override
//    public Optional<TEntity> findById(TKey tKey) {
//        return Optional.empty();
//    }
//
//    @Override
//    public boolean existsById(TKey tKey) {
//        return false;
//    }
//
//    @Override
//    public Iterable<TEntity> findAll() {
//        return null;
//    }
//
//    @Override
//    public Iterable<TEntity> findAllById(Iterable<TKey> tKeys) {
//        return null;
//    }
//
//    @Override
//    public long count() {
//        return 0;
//    }
//
//    @Override
//    public void deleteById(TKey tKey) {
//
//    }
//
//    @Override
//    public void delete(TEntity entity) {
//
//    }
//
//    @Override
//    public void deleteAllById(Iterable<? extends TKey> tKeys) {
//
//    }
//
//    @Override
//    public void deleteAll(Iterable<? extends TEntity> entities) {
//
//    }
//
//    @Override
//    public void deleteAll() {
//
//    }
//
//    @Override
//    public Iterable<TEntity> findAll(Sort sort) {
//        return null;
//    }
//
//    @Override
//    public Page<TEntity> findAll(Pageable pageable) {
//        return null;
//    }
//
////    @Autowired
////    @Qualifier("elasticsearchRestTemplate")
////    protected ElasticsearchRestTemplate elasticsearchRestTemplate;
//
//    // 这里可以添加 ES 相关的通用方法
//}