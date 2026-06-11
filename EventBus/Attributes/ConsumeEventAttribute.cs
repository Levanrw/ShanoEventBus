using System.Diagnostics.CodeAnalysis;

namespace ShanoEventBus.Attributes
{
    [ExcludeFromCodeCoverage]
    [AttributeUsage(AttributeTargets.Class, AllowMultiple = true)]
    public class ConsumeEventAttribute(
         string eventType,
         bool checkPredecessor = true,
         bool checkDuplicate = true,
         int failedRetryCount = int.MaxValue

        ) : Attribute
    {
        public string EventType { get; set; } = eventType;

        public bool CheckPredecessor { get; set; } = checkPredecessor;

        public bool CheckDuplicate { get; set; } = checkDuplicate;

        public int FailedRetryCount { get; set; } = failedRetryCount;
    }
}
