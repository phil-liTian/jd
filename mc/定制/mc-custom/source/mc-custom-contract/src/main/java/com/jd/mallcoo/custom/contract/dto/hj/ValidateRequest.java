package com.jd.mallcoo.custom.contract.dto.hj;

import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;

public class ValidateRequest extends BaseMallIDRequest {
    private String lot_number;
    private String captcha_output;
    private String pass_token;
    private String gen_time;

    public String getLot_number() {
        return lot_number;
    }

    public void setLot_number(String lot_number) {
        this.lot_number = lot_number;
    }

    public String getCaptcha_output() {
        return captcha_output;
    }

    public void setCaptcha_output(String captcha_output) {
        this.captcha_output = captcha_output;
    }

    public String getPass_token() {
        return pass_token;
    }

    public void setPass_token(String pass_token) {
        this.pass_token = pass_token;
    }

    public String getGen_time() {
        return gen_time;
    }

    public void setGen_time(String gen_time) {
        this.gen_time = gen_time;
    }
}
