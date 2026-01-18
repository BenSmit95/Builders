namespace Benjitek.Builders;

public interface IAddable<TSelf, TOther>
{
    public TSelf Add(TOther other);
}
