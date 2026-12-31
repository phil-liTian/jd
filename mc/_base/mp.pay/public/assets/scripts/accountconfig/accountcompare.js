var accountCompare = function () {
    var init= function() {
        var labels = $("label[name=compareto]");
        for (var i = 0; i < labels.length; i++) {
            var label = $(labels[i]);
            var compare = $('label[name=' + $(labels[i]).data("name") + ']');
            if (label.test().trim() != compare.text().trim()) {
                $(labels[i]).css('color', 'red');
            } else {
                $(label).hide();
                $(compare).hide();
            }
        }
        var tareas = $("textarea[name=compareto]");
        for (var j = 0; j < tareas.length; j++) {
            var tarea = $(tareas[j]);
            var comparetarea = $('textarea[name=' + $(tareas[j]).data("name") + ']');
            if (tarea.val().trim() != comparetarea.val().trim()) {
                $(tareas[j]).css('color', 'red');
            } else {
                $(tarea).hide();
                $(comparetarea).hide();
            }
        }
    }
    return {
        init:init
    }
}()