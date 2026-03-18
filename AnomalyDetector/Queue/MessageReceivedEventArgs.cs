using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AnomalyDetector.Queue
{
    public record class MessageReceivedEventArgs(string Message, string RoutingKey);
}