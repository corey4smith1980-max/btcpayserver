using BTCPayServer.Abstractions.Models;

namespace BTCPayServer.Plugins
{
    public class BTCPayServerPlugin : BaseBTCPayServerPlugin
    {
        public override string Identifier { get; } = nameof(BTCPayServer);
        public override string Name { get; } = "VastMind Pay";
        public override string Description { get; } = "VastMind Pay core system";

    }
}
