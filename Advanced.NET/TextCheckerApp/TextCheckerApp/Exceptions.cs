using System;
using System.Runtime.Serialization;

namespace TextCheckerApp
{
    [Serializable]
    public class ContainsNumberException : Exception
    {
        public ContainsNumberException() { }
        public ContainsNumberException(string message) : base(message) { }
        public ContainsNumberException(string message, Exception inner) : base(message, inner) { }
        protected ContainsNumberException(SerializationInfo info, StreamingContext context) : base(info, context) { }
    }

    [Serializable]
    public class ContainsLetterFException : Exception
    {
        public ContainsLetterFException() { }
        public ContainsLetterFException(string message) : base(message) { }
        public ContainsLetterFException(string message, Exception inner) : base(message, inner) { }
        protected ContainsLetterFException(SerializationInfo info, StreamingContext context) : base(info, context) { }
    }

    [Serializable]
    public class ContainsAlotException : Exception
    {
        public ContainsAlotException() { }
        public ContainsAlotException(string message) : base(message) { }
        public ContainsAlotException(string message, Exception inner) : base(message, inner) { }
        protected ContainsAlotException(SerializationInfo info, StreamingContext context) : base(info, context) { }
    }
}
