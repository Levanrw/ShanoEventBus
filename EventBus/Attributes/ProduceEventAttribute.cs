using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text;

namespace ShanoEventBus.Attributes
{
    [ExcludeFromCodeCoverage]
    [AttributeUsage(AttributeTargets.Class)]
    public class ProduceEventAttribute (string topic, string eventType) : Attribute
    {
        public string Topic { get; set; } = topic;

        public string EventType { get; set; } = eventType;
    }
}
