using IVSoftware.OnePage.Portable.Interface.Clickables;
using IVSoftware.OnePage.Portable.Interface.Mappable;
using IVSoftware.OnePage.Portable.Interface.Mappable.PCI;
using System;
using System.ComponentModel;
using IVSoftware.OnePage.Portable.Mappable;
using IVSoftware.OnePage.Portable.Interface.Mappable.Attributes;
using IVSoftware.OnePage.Portable.Mappable.PCI;
using IVSoftware.Portable.Xml.Linq.XBoundObject;
namespace MappableSynchronization.Generated;
public enum OPSynchronizationBlankId { Create, }

    public interface IOnePageSynchronizationBlank
    : IOnePageMappable
    { }

    /// <summary>
    /// Owns this component's portable behavior through the shared mappable base.
    /// </summary>
    public class OPSynchronizationBlankImpl 
	: OPMappableImpl
	, IOnePageSynchronizationBlank
	, IOnePagePortableContext
    {
        /// <summary>
        /// Discovers the platform peer through the shared construction pipeline.
        /// </summary>
        public OPSynchronizationBlankImpl() : this(null) { }

        /// <summary>
        /// Retains the supplied platform peer without discovering another.
        /// </summary>		
        [Agent(AgentGuidance.ExplicitlyNotApproved)]
        public OPSynchronizationBlankImpl(IOnePagePlatformContext? platformContext)
            : base(platformContext)
        {
            if (
                this.GetDerivedIMappable() 
                is { IsInterface: true } type
                && type == typeof(IOnePageSynchronizationBlank))
            {
                XOP.SetBoundAttributeValue(this, "SynchronizationBlank".ToLower());
            }
        }
		
        public override Enum DefaultOnePageId => OPSynchronizationBlankId.Create.Auto();

        /// <summary>
        /// Exposes the platform peer through the shared component contract.
        /// </summary>		
        [Agent(AgentGuidance.ExplicitlyNotApproved)]
        public new IOnePageSynchronizationBlank? PlatformContext
        {
            get => (IOnePageSynchronizationBlank?)base.PlatformContext;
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