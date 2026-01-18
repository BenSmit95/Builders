namespace Benjitek.Builders;

public static class AddableExtensions
{
    #region Struct

    extension<TSelf, TOther>(IAddable<TSelf, TOther> subject) where TOther : struct
    {
        public TSelf AddOptional(TOther? other)
        {
            if (subject is not TSelf)
            {
                throw new ArgumentException($"The subject must be of type {typeof(TSelf).FullName}.");
            }

            if (other is null)
            {
                return (TSelf)subject;
            }

            return subject.Add(other.Value);
        }
    }

    #endregion

    #region Class

    extension<TSelf, TOther>(IAddable<TSelf, TOther> subject) where TOther : class
    {
        public TSelf AddOptional(TOther? other)
        {
            if (subject is not TSelf)
            {
                throw new ArgumentException($"The subject must be of type {typeof(TSelf).FullName}.");
            }

            if (other is null)
            {
                return (TSelf)subject;
            }

            return subject.Add(other);
        }
    }

    #endregion
}
