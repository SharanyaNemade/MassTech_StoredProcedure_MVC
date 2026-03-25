$(document).ready(function () {
    FetchManagerDetails();
});


$("#addM").click(function () {
    $("#exampleModal").modal('show');
});


$('#savebtn').click(function () {
    var obj = {
        mname: $("#mname").val()
    };

    $.ajax({
        url: 'Ajax/AddManager',
        type: 'POST',
        dataType: 'json',
        data: obj,
        success: function () {
            alert('Manager Added Successfully');
            $("#exampleModal").modal('hide');
            FetchManagerDetails();
        },

        error: function () {
            alert('something went wrong');
        }
    });
});



function FetchManagerDetails()
{
    $.ajax({
        url: '/Ajax/FetchManager',
        type: 'GET',
        dataType: 'json',
        success: function (res) {
            var obj = '';
            $.each(res, function (index, item) {
                obj += '<tr>';
                obj += '<td>' + item.mid + '</td>';
                obj += '<td>' + item.mname + '</td>';
                obj += '<td><a>Edit</a></td>';
                obj += '</tr>';
            });

            $("#managerdata").html(obj);
        },

        error: function () {
            alert('Something is wrong');
        }
    });
}