// Nemesis-owned expansion of opportable for Button.
// Keep component behavior in Nemesis_CanonicalValues.cs.
using System;
using System.ComponentModel;
using System.Threading.Tasks;
using IVSoftware.OnePage.Portable.Interface.Mappable.Attributes;
using IVSoftware.OnePage.Portable.Mappable;
using IVSoftware.OnePage.Portable.Interface.Mappable;
using IVSoftware.OnePage.Portable.Interface.Mappable.PCI;
using IVSoftware.Portable.Xml.Linq;
using IVSoftware.Portable.Xml.Linq.XBoundObject;

namespace IVSoftware.OnePage.Maui.Mappable.Verification.Nemesis;

public enum OPNemesisPciButtonId { Create, }

    public interface IOnePageNemesisPciButton
    : IOnePageMappable, INemesisPciValues
    { }

	[OnePageSnippetGuidance("Recommended: Copy to a separate file to implement the specialized interface.")]
    partial class OPNemesisPciButtonImpl
	: IOnePageNemesisPciButton
    { }

    /// <summary>
    /// Owns this component's portable behavior through the shared mappable base.
    /// </summary>
	[Agent(AgentGuidance.ExplicitlyNotApproved)]
    public partial class OPNemesisPciButtonImpl
	: OPMappableImpl
	, IOnePagePortableContext
    {
        /// <summary>
        /// Discovers the platform peer through the shared construction pipeline.
        /// </summary>
        public OPNemesisPciButtonImpl() : this(null) { }

        /// <summary>
        /// Retains the supplied platform peer without discovering another.
        /// </summary>
        [Agent(AgentGuidance.ExplicitlyNotApproved)]
        public OPNemesisPciButtonImpl(IOnePagePlatformContext? platformContext)
            : base(platformContext)
        { }

        /// <summary>
        /// Customization hook - defer, cancel, or customize self-binding of XBoundAttribute.
        /// </summary>
        /// <remarks>
        /// - Provides "substantial compliance" with the intent of getting clear
        ///   of the constructor.
        /// - When an OPMappableImpl subclass implements IOnePageMappable by
        ///   composition, it is especially important to be clear of the constructor
        ///   before accessing XOP. Reciprocal peer attachment may still be underway.
        /// - The base implementation owns self-binding and XOP provisioning.
        /// - Technically, initialization can begin while construction is still underway.
        /// - Remove this override when no additional initialization is required.
        /// </remarks>
        protected override async Task InitializeAsync()
        {
            await base.InitializeAsync();
        }

		/// <summary>
        /// Provides a stable default identity allocated once per instance.
        /// </summary>
        /// <remarks>
        /// The property initializer calls Auto() once during construction.
        /// An expression-bodied getter would allocate on every read, changing
        /// OnePageId while its backing field remains null.
        /// </remarks>
        public override Enum DefaultOnePageId { get; } = OPNemesisPciButtonId.Create.Auto();

        private string DebuggerDisplay => OnePageId.ToFullKey();

        /// <summary>
        /// Exposes the platform peer through the shared component contract.
        /// </summary>
        [Agent(AgentGuidance.ExplicitlyNotApproved)]
        public new IOnePageNemesisPciButton? PlatformContext
        {
            get => (IOnePageNemesisPciButton?)base.PlatformContext;
        }

        /// <summary>
        /// Keeps component-specific reactions within the shared property authority epoch.
        /// </summary>
        [Agent(AgentGuidance.ExplicitlyNotApproved)]
        protected override void OnPropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            var auth = PCIAuthorities[e.PropertyName ?? string.Empty];
            using (auth.RequestAuthority(Provenance.Portable))
            {
                base.OnPropertyChanged(sender, e);
            }
        }
    }
