var ComponentsTypeahead = function () {

    var handleTwitterTypeahead = function () {

        $.ajax({
            url: "/Inicio/BuscarProductos",
            type: 'POST',
            dataType: "json",
            success: function (data) {

                var arr = [];
                for (var x in data) {
                    arr.push({ "ItemName": data[x].ItemName, "ItemCode": data[x].ItemCode });
                }

                var numbers = new Bloodhound({
                    datumTokenizer: function (d) { return Bloodhound.tokenizers.whitespace(d.ItemName); },
                    queryTokenizer: Bloodhound.tokenizers.whitespace,
                    local: arr
                });
                numbers.initialize();

                var $inputs = $('#myForm :input');

                $inputs.each(function () {

                    // instantiate the typeahead UI
                    if (App.isRTL()) {
                        $('#' + this.name).attr("dir", "rtl");
                    }
                    $('#' + this.name).typeahead(null, {
                        displayKey: 'ItemName',
                        hint: (App.isRTL() ? false : true),
                        source: numbers.ttAdapter()
                    });

                });
            }
        })

    }

    //var handleTwitterTypeaheadModal = function() {

    //    // Example #1
    //    // instantiate the bloodhound suggestion engine
    //    var numbers = new Bloodhound({
    //      datumTokenizer: function(d) { return Bloodhound.tokenizers.whitespace(d.num); },
    //      queryTokenizer: Bloodhound.tokenizers.whitespace,
    //      local: [
    //        { num: 'metronic' },
    //        { num: 'keenthemes' },
    //        { num: 'metronic theme' },
    //        { num: 'metronic template' },
    //        { num: 'keenthemes team' }
    //      ]
    //    });
         
    //    // initialize the bloodhound suggestion engine
    //    numbers.initialize();
         
    //    // instantiate the typeahead UI
    //    if (App.isRTL()) {
    //      $('#typeahead_example_modal_1').attr("dir", "rtl");  
    //    }
    //    $('#typeahead_example_modal_1').typeahead(null, {
    //      displayKey: 'num',
    //      hint: (App.isRTL() ? false : true),
    //      source: numbers.ttAdapter()
    //    });

        

    //}

    return {
        //main function to initiate the module
        init: function () {
            handleTwitterTypeahead();
            //handleTwitterTypeaheadModal();
        }
    };

}();

jQuery(document).ready(function() {    
    ComponentsTypeahead.init(); 
});