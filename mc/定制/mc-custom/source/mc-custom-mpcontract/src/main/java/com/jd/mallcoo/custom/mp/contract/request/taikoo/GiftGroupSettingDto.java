package com.jd.mallcoo.custom.mp.contract.request.taikoo;

import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;

import java.util.List;

/**
 * @Author penghaiqing3
 * @Date 2025/4/7 14:46
 * @Desc TODO
 */
public class GiftGroupSettingDto extends BaseMallIDRequest {

    private long id;

    private String groupCode;

    private List<CustomGroupDto> gifts;

    private List<SelectedGiftDto> selectedGifts;

    public static class CustomGroupDto {
        private String label;
        private String value;


        public String getLabel() {
            return label;
        }

        public void setLabel(String label) {
            this.label = label;
        }

        public String getValue() {
            return value;
        }

        public void setValue(String value) {
            this.value = value;
        }
    }

    public String getGroupCode() {
        return groupCode;
    }

    public void setGroupCode(String groupCode) {
        this.groupCode = groupCode;
    }

    public List<CustomGroupDto> getGifts() {
        return gifts;
    }

    public void setGifts(List<CustomGroupDto> gifts) {
        this.gifts = gifts;
    }

    public long getId() {
        return id;
    }

    public void setId(long id) {
        this.id = id;
    }

    public List<SelectedGiftDto> getSelectedGifts() {
        return selectedGifts;
    }

    public void setSelectedGifts(List<SelectedGiftDto> selectedGifts) {
        this.selectedGifts = selectedGifts;
    }

    public static class SelectedGiftDto {
        private long id;
        private String settingName;

        public long getId() {
            return id;
        }

        public void setId(long id) {
            this.id = id;
        }

        public String getSettingName() {
            return settingName;
        }

        public void setSettingName(String settingName) {
            this.settingName = settingName;
        }
    }
}
