$(function(){
  function fetchTickets(){
    const s = $('#search').val();
    $.get('/api/tickets', { search: s }, function(data){
      const rows = data.items.map(t => `<tr>
        <td>${t.id}</td><td>${t.title}</td><td>${t.status}</td><td>${t.priority}</td><td>${t.assignedTo || ''}</td>
        <td>
          <button class="status" data-id="${t.id}" data-status="InProgress">Start</button>
          <button class="status" data-id="${t.id}" data-status="Resolved">Resolve</button>
          <button class="delete" data-id="${t.id}">Delete</button>
        </td>
      </tr>`);
      $('#tickets tbody').html(rows.join(''));
    });
  }
  $('#refreshBtn').on('click', fetchTickets);
  $('#createBtn').on('click', function(){
    const payload = {
      title: $('#title').val(),
      assignedTo: $('#assignedTo').val(),
      priority: $('#priority').val(),
      tags: $('#tags').val(),
      description: $('#description').val()
    };
    $.ajax({
      url: '/api/tickets', method: 'POST', contentType: 'application/json',
      data: JSON.stringify(payload),
      success: function(){ fetchTickets(); }
    });
  });
  $('#tickets').on('click', 'button.status', function(){
    const id = $(this).data('id');
    const status = $(this).data('status');
    $.ajax({ url: `/api/tickets/${id}/status/${status}`, method: 'PATCH', success: fetchTickets });
  });
  $('#tickets').on('click', 'button.delete', function(){
    const id = $(this).data('id');
    $.ajax({ url: `/api/tickets/${id}`, method: 'DELETE', success: fetchTickets });
  });
  fetchTickets();
});