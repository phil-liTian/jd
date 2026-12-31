package com.jd.mallcoo.mp.user.common;

import org.modelmapper.ModelMapper;
import org.modelmapper.convention.MatchingStrategies;
import org.springframework.util.CollectionUtils;

import java.util.ArrayList;
import java.util.List;
import java.util.Objects;
import java.util.stream.Collectors;

/**
 * 对象转换器
 *
 * @author damon
 * @date 2020-08-14
 */
public class ModelConverter {
    private static final ModelMapper modelMapper = new ModelMapper();

    static {
        modelMapper.getConfiguration().setMatchingStrategy(MatchingStrategies.STRICT);
    }

    public static <R> R toVo(Object dto, Class<R> clazz) {
        if (dto == null) {
            return null;
        }
        return modelMapper.map(dto, clazz);
    }

    public static <R> List<R> toVos(List<?> dos, Class<R> clazz) {
        if (CollectionUtils.isEmpty(dos)) {
            return new ArrayList<>();
        }
        return dos.stream()
                .map(obj -> toVo(obj, clazz))
                .filter(Objects::nonNull)
                .collect(Collectors.toList());
    }

    /**
     * Pager对象转换
     *
     * @param dos   需要转换的文档
     * @param clazz 需要转换的目标类型
     * @return 转换后的结果
     * @author xyy
     * @date 2020-08-28
     */
    public static <R> Pager<R> pagerToVos(Pager<?> dos, Class<R> clazz) {
        if (dos == null || CollectionUtils.isEmpty(dos.getData())) {
            return new Pager<>(0, 0, 0, null);
        }
        List<?> list = dos.getData();
        var result = list.stream()
                .map(obj -> toVo(obj, clazz))
                .filter(Objects::nonNull)
                .collect(Collectors.toList());
        return new Pager<>(dos.getPageIndex(), dos.getPageSize(), dos.getTotalCount(), result);
    }
}
