function AjaxFinish() {
    $('.spinnerAJAXPolanco').remove();

}


function AjaxIni(divid) {

    var target = divid;
    var el = $('<div class="spinnerAJAXPolanco" />').width(target.width()).height(target.height());
    target.prepend(el);
   


}