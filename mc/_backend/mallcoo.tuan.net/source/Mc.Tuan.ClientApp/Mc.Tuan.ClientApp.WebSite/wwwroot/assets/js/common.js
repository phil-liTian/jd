//·µ»Ø¶¥²¿
$(window).bind("scroll", function () {
	var obj = $(".backtop");
	if ($(window).scrollTop() >= 200) {
		obj.show("slow");
	}
	else {
		obj.hide("slow");
	}
}).scroll();