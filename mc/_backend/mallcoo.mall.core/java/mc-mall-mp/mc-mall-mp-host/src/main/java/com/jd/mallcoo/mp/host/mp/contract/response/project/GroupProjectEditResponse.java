package com.jd.mallcoo.mp.host.mp.contract.response.project;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

/**
 * 集团项目编辑响应
 */
@Data
@Schema(description = "集团项目编辑响应")
public class GroupProjectEditResponse {

    @Schema(description = "商场分组信息")
    private MallGroupDto mallGroup;

    @Schema(description = "会员积分池列表")
    private List<MemberBonusPoolDto> memberBonusPoolList;

    @Schema(description = "会员池列表")
    private List<MemberPoolDto> memberPoolList;

    @Schema(description = "积分池列表")
    private List<BonusPoolDto> bonusPoolList;

    @Schema(description = "商场列表")
    private List<MallSimpleDto> mallList;

    @Schema(description = "项目信息")
    private GroupProjectDto project;

    /**
     * 商场分组DTO
     */
    @Data
    @Schema(description = "商场分组信息")
    public static class MallGroupDto {
        @Schema(description = "ID")
        private Long id;

        @Schema(description = "名称")
        private String name;
    }

    /**
     * 会员积分池DTO
     */
    @Data
    @Schema(description = "会员积分池信息")
    public static class MemberBonusPoolDto {
        @Schema(description = "ID")
        private Long id;

        @Schema(description = "名称")
        private String name;
    }

    /**
     * 会员池DTO
     */
    @Data
    @Schema(description = "会员池信息")
    public static class MemberPoolDto {
        @Schema(description = "ID")
        private Long id;

        @Schema(description = "名称")
        private String name;
    }

    /**
     * 积分池DTO
     */
    @Data
    @Schema(description = "积分池信息")
    public static class BonusPoolDto {
        @Schema(description = "ID")
        private Long id;

        @Schema(description = "名称")
        private String name;
    }

    /**
     * 商场简单信息DTO
     */
    @Data
    @Schema(description = "商场简单信息")
    public static class MallSimpleDto {
        @Schema(description = "ID")
        private Long id;

        @Schema(description = "名称")
        private String name;
    }

    /**
     * 集团项目DTO
     */
    @Data
    @Schema(description = "集团项目信息")
    public static class GroupProjectDto {
        @Schema(description = "ID")
        private Long id;

        @Schema(description = "名称")
        private String name;

        @Schema(description = "集团ID")
        private Long groupId;
    }
}
