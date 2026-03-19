using AnomalyDetector.Db.Models;
using Microsoft.AspNetCore.SignalR;

namespace AnomalyDetector.Signal;
public class AlertSystemHub : Hub<IAlertClient>
{
    public async Task SendAlert(AlertType type, ServerStatistics stats)
        => await Clients.All.ReceiveAlert(type, stats);
    
}

