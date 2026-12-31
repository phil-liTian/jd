package com.jd.mallcoo.invitelease.common.utils;


import org.modelmapper.ModelMapper;
import org.modelmapper.convention.MatchingStrategies;

import java.util.ArrayList;
import java.util.List;
import java.util.Objects;
import java.util.stream.Collectors;

public class ModelConverterUtil {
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
        if (dos==null || dos.isEmpty()) {
            return new ArrayList<>();
        }
        return dos.stream()
                .map(obj -> toVo(obj, clazz))
                .filter(Objects::nonNull)
                .collect(Collectors.toList());
    }
    public static <R> List<R> toVos(List<?> dos, Class<R> clazz,AdviceConvert fun) {
        if (dos==null || dos.isEmpty()) {
            return new ArrayList<>();
        }
        if(fun==null){
            return toVos(dos,clazz);
        }
        return dos.stream()
                .map(obj -> {
                    var data=  toVo(obj, clazz);
                    fun.adviceConvert(obj,data);
                    return  data;
                })
                .filter(Objects::nonNull)
                .collect(Collectors.toList());
    }

    public static <R> R toVo(Object dto, Class<R> clazz,AdviceConvert fun) {
        if (dto == null) {
            return null;
        }
        var data= modelMapper.map(dto, clazz);
        fun.adviceConvert(dto,data);
        return data;
    }

}
