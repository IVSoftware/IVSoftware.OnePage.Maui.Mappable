#if DECK_HOST_SOURCE
using IVSoftware.OnePage.Portable.Interface.Deck;
using IVSoftware.OnePage.Portable.Deck;
#endif
using IVSoftware.OnePage.Portable.Interface.Clickables;
using IVSoftware.OnePage.Portable.Interface.Mappable;
using IVSoftware.OnePage.Portable.Interface.Mappable.Attributes;
using IVSoftware.OnePage.Portable.Interface.Mappable.Enums;
using IVSoftware.OnePage.Portable.Mappable.Agent.Staged;
using IVSoftware.OnePage.Portable.Mappable.Collections;
using IVSoftware.OnePage.Portable.Mappable.MSTest.TestFixtures;
using IVSoftware.Portable.Disposable;
using IVSoftware.Portable.Xml.Linq;
using IVSoftware.Portable.Xml.Linq.XBoundObject;
using IVSoftware.WinOS.MSTest.Extensions;
using System.Collections.Specialized;
using System.Diagnostics;
using System.Xml.Linq;


namespace IVSoftware.OnePage.Portable.Mappable.MSTest
{
    [TestClass]
    [Agent(AgentGuidance.ExplicitlyNotApproved)]
    public sealed class TestClass_Genesis
    {
#if false && GENESIS_ABSTRACT        
        #region O N E    P A G E    D E F I N I T I O N S
        XOP means XElement for OnePage.
        OPM means OnePageMappable (some concrete implemented of IOnePageMappable).
        OPID means OnePageId, a non-nullable property of OPM.
        #endregion O N E    P A G E    D E F I N I T I O N S


        #region G E N E S I S    I N V A R I A N T S
        An XOP that holds any bound IOnePageMappable must always carry a bound Enum for its OnePageId (OPID).
        This bound OPID is allowed to be IsAuto().
        #endregion G E N E S I S    I N V A R I A N T S
        
        #region G E N E S I S   D K L
        Genesis detects when OPM objects join as XBoundAttribute, for example when:
        - An XOP joins Framework
        - An XBA joins an XOP (but only if XOP has already joined the Framework)

        Genesis arbitrates the best OPID and distributes it uniformly on the XOP.
        In the absence of [DualKeyLookupIgnore], Genesis looks for a DKL ancestor and cross-indexes the OPID<=>XOP.
        It does not replace an identical KVP.
        #endregion G E N E S I S    D K L
        
#endif

        [AgentSkill(
            "Clipboard assistance when authoring test limits",
            "ToClipboard copies raw output; ToClipboardAssert and ToClipboardExpected prepare text for a developer to paste into test source.",
            "Clipboard helpers support authoring. Reviewed expected values and assertions define the regression test independently of the clipboard.",
            "This method guards its clipboard helper calls with Debugger.IsAttached. Preserve those guards and the handwritten test limits.",
            "Ask the user for clipboard access before running these verifications; helper calls can overwrite the user's current clipboard contents.",
            "Resolve clipboard permission explicitly rather than omitting handwritten verification, removing authoring helpers, or weakening assertions.",
            "Review generated limits before accepting them as the expected baseline; never regenerate expected values merely to make a failing test pass.")]
        [AgentSkill<IVSCodeStyleAgentSkill>(IVSCodeStyleAgentSkill.NamedAssertionArguments,
            "Trace each setup, action and result through the Genesis subtests.")]
        [TestMethod, DoNotParallelize]        
        public async Task Test_GenesisBatteries()
        {
            using var te = this.OnePageTestableEpoch();

            using var local = this.WithOnDispose(
                onInit: (sender, e) =>
                {
                    Framework.Model.RemoveAll();
                },
                onDispose: (sender, e) =>
                {
                    Framework.Model.RemoveAll();
                });

            string actual, expected;
            List<string> builder = new();
            Enum? opid;
            XElement? deck;
            IOnePageDualKeyLookup dkl = new OPDualKeyLookupImpl();
            await dkl.Ready;

            subtest_SetupDKL();
            subtest_UnattachedXOP_HasOPID();
            subtest_JoiningObjectsAdoptOPID();
            subtest_PreboundXOPJoinsFramework_ArbitratesAndDistributesOPID();
            await subtest_XBAJoinsAttachedXOP_ArbitratesAndDistributesOPID();
            await subtest_XBAJoinsDetachedXOP_DefersIndexingUntilFrameworkJoin();
            await subtest_PlainDKLUpgradesToOnePageDKLOnObjectBound();
            await subtest_DKL_CrossIndexesWinningOPID();
            await subtest_DKL_IdenticalMappingIsNotReplaced();
            await subtest_DualKeyLookupIgnore_PreservesOPIDWithoutDKLMapping();
#if DECK_HOST_SOURCE
            await subtest_DeckHost_DistinguishesDeckScopedSettings();
#endif

            #region S U B T E S T S
            void subtest_SetupDKL()
            {
                var xba = dkl.XOP.Attribute(nameof(StdOnePageXAttributeName.opdkl)) as XBoundAttribute;
                Assert.IsNotNull(xba);
                Assert.AreSame(
                    expected: dkl,
                    actual: xba.Tag
                );
                XElement deck =
                    dkl
                    .XOP
                    .WithCustomAutoId<OPDualKeyLookupID>(0);

                deck.Name = nameof(StdOnePageXElementName.deck);
                Framework
                    .Model
                    .Add(deck);
                Assert.AreSame(
                    expected: xba,
                    actual: deck.Attribute(nameof(StdOnePageXAttributeName.opdkl))
                );
                Assert.AreSame(
                    expected: dkl,
                    actual: xba.Tag
                );
                Assert.AreSame(
                    expected: dkl,
                    actual: deck.To<OPDualKeyLookupImpl>()
                );

                actual = Framework.Model.ToString();
                if (Debugger.IsAttached) actual.ToClipboardExpected();
                { }
                expected = @" 
<model>
  <deck opid=""[OPDualKeyLookupID.0]"" opdkl=""[OPDualKeyLookupImpl]"" />
</model>"
                ;
                Assert.AreEqual(
                    expected: expected.NormalizeResult(),
                    actual: actual.NormalizeResult(),
                    message: "Expecting DKL with OPID."
                );
            }

            void subtest_UnattachedXOP_HasOPID()
            {
                var opm = new OPTButtonImpl();

                // First time. NOTE:
                // From Framework.GetAutoIncrementUINT()
                // "We *could* increment per-type, but deliberately choose not to."
                // ∴ We are *not* expecting OnePageMappableId.268435457.
                opid = opm.OnePageId;
                actual = opm.XOP.ToString();
                if (Debugger.IsAttached) actual.ToClipboardExpected();
                { }
                expected = @" 
<xop opid=""[OPTButtonImplId.268435457]"" optb=""[OPTButtonImpl]"" />"
                ;

                Assert.AreEqual(
                    expected: expected.NormalizeResult(),
                    actual: actual.NormalizeResult(),
                    message: "Expecting auto."
                );

                // Second time
                opid = opm.OnePageId;
                actual = opm.XOP.ToString();

                // Reuse expected
                Assert.AreEqual(
                    expected: expected.NormalizeResult(),
                    actual: actual.NormalizeResult(),
                    message: "Expecting auto."
                );


                actual = Framework.Model.ToString();
                if (Debugger.IsAttached) actual.ToClipboardExpected();
                { }
                expected = @" 
<model>
  <deck opid=""[OPDualKeyLookupID.0]"" opdkl=""[OPDualKeyLookupImpl]"" />
</model>"
                ;

                Assert.AreEqual(
                    expected: expected.NormalizeResult(),
                    actual: actual.NormalizeResult(),
                    message: "Expecting DKL only."
                );

                deck = Framework.Model.Element(nameof(StdOnePageXElementName.deck));


                using (this.WithOnDispose(
                    onInit: (sender, e) =>
                    {
                        dkl.BeforeModifyMapping += localBeforeModifyMapping;
                    },
                    onDispose: (sender, e) =>
                    {
                        dkl.BeforeModifyMapping -= localBeforeModifyMapping;
                    }))
                {
                    deck?.Add(opm.XOP);
                }

                void localBeforeModifyMapping(object? sender, BeforeModifyMappingCancelEventArgs e)
                {
                    throw new NotImplementedException();
                }

                actual = Framework.Model.ToString();
                if (Debugger.IsAttached) actual.ToClipboardExpected();
                { }
                expected = @" 
<model>
  <deck opid=""[OPDualKeyLookupID.0]"" opdkl=""[OPDualKeyLookupImpl]"">
    <xop opid=""[OPTButtonImplId.268435457]"" optb=""[OPTButtonImpl]"" />
  </deck>
</model>"
                ;

                Assert.AreEqual(
                    expected: expected.NormalizeResult(),
                    actual: actual.NormalizeResult(),
                    message: "Expecting result to match."
                );
            }

            void subtest_JoiningObjectsAdoptOPID()
            {
                Assert.AreSame(
                    expected: dkl,
                    actual: deck?.To<OPDualKeyLookupImpl>()
                );
                Assert.IsTrue(
                    condition: dkl?.EnumKeys.Count == 1,
                    message: "Expecting the first OPM has entered the DKL"
                );

                XElement xop = dkl[(OPTButtonImplId)268435457];
                Assert.IsInstanceOfType<XElement>(
                    value: xop,
                    message: "Expecting an XOP instance that we can add more XBA to."
                );


                actual = xop.ToString();
                if (Debugger.IsAttached) actual.ToClipboardExpected();
                { }
                expected = @" 
<xop opid=""[OPTButtonImplId.268435457]"" optb=""[OPTButtonImpl]"" />"
                ;

                var opm = new OPTEditViewImpl();

                actual = opm.XOP.ToString();
                if (Debugger.IsAttached) actual.ToClipboardExpected();
                { }
                expected = @" 
<xop opid=""[AddEditDeleteMore.Edit]"" optev=""[OPTEditViewImpl]"" />"
                ;

                Assert.AreEqual(
                    expected: expected.NormalizeResult(),
                    actual: actual.NormalizeResult(),
                    message: "Expecting the edit view to self-bind before it joins the button."
                );

                xop
                    .SetBoundAttributeValue(
                        opm, 
                        name: opm.GetType().ToLowerCaseNameFromUpperCaseCharacters());


                actual = Framework.Model.ToString();
                if (Debugger.IsAttached) actual.ToClipboardExpected();
                { } // <- FIRST TIME ONLY: Adjust the message.
                if (Debugger.IsAttached) actual.ToClipboardAssert("Expecting non-auto to commandeer the XOP.");
                { }
                expected = @" 
<model>
  <deck opid=""[OPDualKeyLookupID.0]"" opdkl=""[OPDualKeyLookupImpl]"">
    <xop opid=""[AddEditDeleteMore.Edit]"" optb=""[OPTButtonImpl]"" optev=""[OPTEditViewImpl]"" />
  </deck>
</model>";

                Assert.AreEqual(
                    expected: expected.NormalizeResult(),
                    actual: actual.NormalizeResult(),
                    message: "Expecting non-auto to commandeer the XOP."
                );
            }
            void subtest_PreboundXOPJoinsFramework_ArbitratesAndDistributesOPID()
            {
                var optb = new OPTButtonImpl();
                var optev = new OPTViewImpl { OnePageId = OPTViewImplId.Scan };

                // Assemble on a plain, detached XOP.
                // Joining Framework will exercise Genesis arbitration.
                XElement xop =
                    new XElement(nameof(StdOnePageXElementName.xop))
                    .WithBoundOPID(optb.OnePageId);

                xop.SetBoundAttributeValue(optb, name: "optb");

                // Gabriel, you unnecessarily hand-wrote these strings;
                Assert.AreEqual(
                    expected: "optb",
                    actual: optb.GetType().ToLowerCaseNameFromUpperCaseCharacters()
                );

                xop.SetBoundAttributeValue(optev, name: "optev");

                actual = xop.ToString();
                if (Debugger.IsAttached) actual.ToClipboardExpected();
                { }
                expected = @" 
<xop opid=""[OPTButtonImplId.268435458]"" optb=""[OPTButtonImpl]"" optev=""[OPTViewImpl]"" />"
                ;

                Assert.AreEqual(
                    expected: expected.NormalizeResult(),
                    actual: actual.NormalizeResult(),
                    message: "Expecting both objects prebound while the detached XOP still carries its auto OPID."
                );

                Assert.IsNotNull(
                    value: deck,
                    message: "Expecting the established deck."
                );
                deck.Add(xop);
                var edit = deck.Elements().First();
                Assert.AreEqual(
                    expected: (Enum)AddEditDeleteMore.Edit,
                    actual: edit.ToOPID()
                );
                Assert.IsFalse(dkl.TryGetValue(edit, out _));
                Assert.IsFalse(dkl.TryGetValue(AddEditDeleteMore.Edit, out _));

                Assert.AreEqual(
                    expected: 1,
                    actual: dkl.EnumKeys.Count,
                    message: "Only Scan participates in the lookup. Edit retains its bound identity."
                );
                Assert.AreSame(
                    expected: xop,
                    actual: dkl[OPTViewImplId.Scan]
                );
                Assert.AreEqual(
                    expected: (Enum)OPTViewImplId.Scan,
                    actual: dkl[xop]
                );

                actual = Framework.Model.ToString();
                if (Debugger.IsAttached) actual.ToClipboardExpected();
                { }
                expected = @" 
<model>
  <deck opid=""[OPDualKeyLookupID.0]"" opdkl=""[OPDualKeyLookupImpl]"">
    <xop opid=""[AddEditDeleteMore.Edit]"" optb=""[OPTButtonImpl]"" optev=""[OPTEditViewImpl]"" />
    <xop opid=""[OPTViewImplId.Scan]"" optb=""[OPTButtonImpl]"" optev=""[OPTViewImpl]"" />
  </deck>
</model>"
                ;

                Assert.AreEqual(
                    expected: expected.NormalizeResult(),
                    actual: actual.NormalizeResult(),
                    message: "Expecting the prebound XOP to adopt the declared OPID when it joins Framework."
                );
            }
            async Task subtest_XBAJoinsAttachedXOP_ArbitratesAndDistributesOPID()
            {
                Framework.Model.RemoveAll();
                te.ResetEpoch();

                dkl = new OPDualKeyLookupImpl();
                await dkl.Ready;
                subtest_SetupDKL();
                deck = dkl.XOP;

                var optb = new OPTButtonImpl();
                var xop = optb.XOP;
                deck.Add(xop);

                Assert.AreSame(
                    expected: deck,
                    actual: xop.Parent
                );
                Assert.IsTrue(optb.OnePageId.IsAuto());
                Assert.AreEqual(
                    expected: optb.OnePageId,
                    actual: xop.ToOPID(out var opidBinding)
                );
                Assert.IsNotNull(opidBinding);

                var optv = new OPTViewImpl { OnePageId = OPTViewImplId.Settings };
                var name = optv.GetType().ToLowerCaseNameFromUpperCaseCharacters();
                xop.SetBoundAttributeValue(optv, name: name);

                actual = Framework.Model.ToString();
                if (Debugger.IsAttached) actual.ToClipboardExpected();
                expected = @"
<model>
  <deck opid=""[OPDualKeyLookupID.0]"" opdkl=""[OPDualKeyLookupImpl]"">
    <xop opid=""[OPTViewImplId.Settings]"" optb=""[OPTButtonImpl]"" optv=""[OPTViewImpl]"" />
  </deck>
</model>";

                Assert.AreEqual(
                    expected: expected.NormalizeResult(),
                    actual: actual.NormalizeResult(),
                    message: "Expecting the incoming declaration to win on the attached XOP."
                );

                Assert.AreSame(
                    expected: optv,
                    actual: (xop.Attribute(name) as XBoundAttribute)?.Tag
                );
                Assert.AreEqual(
                    expected: (Enum)OPTViewImplId.Settings,
                    actual: xop.ToOPID(out var winningBinding)
                );
                Assert.AreSame(
                    expected: opidBinding,
                    actual: winningBinding
                );
                Assert.AreEqual(
                    expected: (Enum)OPTViewImplId.Settings,
                    actual: optv.OnePageId
                );
                Assert.AreEqual(
                    expected: (Enum)OPTViewImplId.Settings,
                    actual: optb.OnePageId,
                    message: "Expecting Genesis to distribute the winning OPID to the original button."
                );
            }
            async Task subtest_XBAJoinsDetachedXOP_DefersIndexingUntilFrameworkJoin()
            {
                Framework.Model.RemoveAll();
                te.ResetEpoch();

                dkl = new OPDualKeyLookupImpl();
                await dkl.Ready;
                subtest_SetupDKL();
                deck = dkl.XOP;

                // The button owns this self-bound XOP before it joins the deck.
                var optb = new OPTButtonImpl();
                var xop = optb.XOP;
                var originalOPID = optb.OnePageId;

                Assert.IsTrue(originalOPID.IsAuto());
                Assert.AreEqual(
                    expected: originalOPID,
                    actual: xop.ToOPID()
                );
                Assert.IsNull(xop.Parent);
                Assert.AreEqual(
                    expected: 0,
                    actual: dkl.EnumKeys.Count
                );

                var optv = new OPTViewImpl { OnePageId = OPTViewImplId.Settings };
                xop.SetBoundAttributeValue(
                    optv,
                    name: optv.GetType().ToLowerCaseNameFromUpperCaseCharacters());

                actual = xop.ToString();
                if (Debugger.IsAttached) actual.ToClipboardExpected();
                expected = @"
<xop opid=""[OPTViewImplId.Settings]"" optb=""[OPTButtonImpl]"" optv=""[OPTViewImpl]"" />";

                Assert.AreEqual(
                    expected: expected.NormalizeResult(),
                    actual: actual.NormalizeResult(),
                    message: "Expecting Genesis arbitration on the detached XOP."
                );

                Assert.AreEqual(
                    expected: (Enum)OPTViewImplId.Settings,
                    actual: xop.ToOPID()
                );
                Assert.AreEqual(
                    expected: (Enum)OPTViewImplId.Settings,
                    actual: optb.OnePageId
                );
                Assert.AreEqual(
                    expected: (Enum)OPTViewImplId.Settings,
                    actual: optv.OnePageId
                );
                Assert.IsNull(xop.Parent);
                Assert.AreEqual(
                    expected: 0,
                    actual: dkl.EnumKeys.Count,
                    message: "Expecting indexing to wait for Framework admission."
                );

                deck.Add(xop);

                Assert.AreSame(
                    expected: deck,
                    actual: xop.Parent
                );
                Assert.AreEqual(
                    expected: 1,
                    actual: dkl.EnumKeys.Count
                );
                Assert.AreSame(
                    expected: xop,
                    actual: dkl[OPTViewImplId.Settings]
                );
                Assert.IsFalse(dkl.TryGetValue(originalOPID, out _));
            }
            async Task subtest_PlainDKLUpgradesToOnePageDKLOnObjectBound()
            {
                Framework.Model.RemoveAll();
                te.ResetEpoch();

                var scan = new XElement(nameof(StdOnePageXElementName.xop));
                var settings = new XElement(nameof(StdOnePageXElementName.xop));
                IDualKeyLookup plain = new DualKeyLookup
                {
                    [OPTViewImplId.Scan] = scan,
                    [OPTViewImplId.Settings] = settings
                };

                // Inspect the live Tag before either host joins Framework.Model.
                const string name = nameof(StdOnePageXAttributeName.opdkl);
                var first = new XElement(nameof(StdOnePageXElementName.deck));
                first.SetBoundAttributeValue(plain, name: name);
                var binding = first.Attribute(name) as XBoundAttribute;
                Assert.IsNotNull(binding);
                Assert.AreNotSame(
                    notExpected: plain,
                    actual: binding.Tag
                );
                Assert.IsInstanceOfType<IOnePageDualKeyLookup>(binding.Tag);
                var upgraded = (IOnePageDualKeyLookup)binding.Tag;
                await upgraded.Ready;

                Assert.AreEqual(
                    expected: 2,
                    actual: upgraded.EnumKeys.Count
                );
                Assert.AreSame(
                    expected: scan,
                    actual: upgraded[OPTViewImplId.Scan]
                );
                Assert.AreSame(
                    expected: settings,
                    actual: upgraded[OPTViewImplId.Settings]
                );
                Assert.AreEqual(
                    expected: (Enum)OPTViewImplId.Scan,
                    actual: upgraded[scan]
                );
                Assert.AreEqual(
                    expected: (Enum)OPTViewImplId.Settings,
                    actual: upgraded[settings]
                );

                // A fresh binding exercises ObjectBound again with a OnePage lookup.
                var second = new XElement(nameof(StdOnePageXElementName.deck));
                second.SetBoundAttributeValue(upgraded, name: name);
                var retained = second.Attribute(name) as XBoundAttribute;
                Assert.IsNotNull(retained);
                Assert.AreSame(
                    expected: upgraded,
                    actual: retained.Tag,
                    message: "Expecting an existing OnePage lookup to be retained by reference."
                );
                Assert.AreSame(
                    expected: upgraded,
                    actual: binding.Tag
                );
            }

            async Task subtest_DKL_CrossIndexesWinningOPID()
            {
                Framework.Model.RemoveAll();
                te.ResetEpoch();

                dkl = new OPDualKeyLookupImpl();
                await dkl.Ready;
                subtest_SetupDKL();
                deck = dkl.XOP;

                var optb = new OPTButtonImpl();
                var xop = optb.XOP;
                var originalOPID = optb.OnePageId;
                Assert.IsTrue(originalOPID.IsAuto());
                deck.Add(xop);

                Assert.AreSame(
                    expected: xop,
                    actual: dkl[originalOPID]
                );
                Assert.AreEqual(
                    expected: originalOPID,
                    actual: dkl[xop]
                );
                Assert.AreEqual(
                    expected: 1,
                    actual: dkl.Count
                );
                Assert.AreEqual(
                    expected: 1,
                    actual: dkl.EnumKeys.Count
                );

                var optv = new OPTViewImpl { OnePageId = OPTViewImplId.Settings };
                xop.SetBoundAttributeValue(
                    optv,
                    name: optv.GetType().ToLowerCaseNameFromUpperCaseCharacters());

                Assert.AreSame(
                    expected: xop,
                    actual: dkl[OPTViewImplId.Settings]
                );
                Assert.AreEqual(
                    expected: (Enum)OPTViewImplId.Settings,
                    actual: dkl[xop]
                );
                Assert.IsFalse(
                    condition: dkl.TryGetValue(originalOPID, out _),
                    message: "Expecting the superseded automatic OPID to be retired."
                );
                Assert.AreEqual(
                    expected: 1,
                    actual: dkl.Count
                );
                Assert.AreEqual(
                    expected: 1,
                    actual: dkl.EnumKeys.Count
                );
            }
            async Task subtest_DKL_IdenticalMappingIsNotReplaced()
            {
                Framework.Model.RemoveAll();
                te.ResetEpoch();

                dkl = new OPDualKeyLookupImpl();
                await dkl.Ready;
                subtest_SetupDKL();
                deck = dkl.XOP;

                var optb = new OPTButtonImpl { OnePageId = OPTViewImplId.Settings };
                var xop = optb.XOP;
                var opid = optb.OnePageId;
                var originalBinding = xop.Attribute(nameof(StdOnePageXAttributeName.opid));
                Assert.IsNotNull(originalBinding);

                int modifications = 0;
                var changes = new List<NotifyCollectionChangedAction>();

                using (this.WithOnDispose(
                    onInit: (sender, e) =>
                    {
                        dkl.BeforeModifyMapping += onBeforeModifyMapping;
                        dkl.CollectionChanged += onCollectionChanged;
                    },
                    onDispose: (sender, e) =>
                    {
                        dkl.BeforeModifyMapping -= onBeforeModifyMapping;
                        dkl.CollectionChanged -= onCollectionChanged;
                    }))
                {
                    // Establish the mapping with both observers in place.
                    deck.Add(xop);

                    Assert.AreEqual(
                        expected: 1,
                        actual: changes.Count,
                        message: "Expecting the initial mapping to be added."
                    );
                    Assert.AreEqual(
                        expected: NotifyCollectionChangedAction.Add,
                        actual: changes[0]
                    );
                    Assert.AreEqual(
                        expected: 0,
                        actual: modifications
                    );
                    Assert.AreSame(
                        expected: xop,
                        actual: dkl[opid]
                    );

                    // A second participant declares the same identity.
                    var optv = new OPTViewImpl { OnePageId = OPTViewImplId.Settings };
                    var name = optv.GetType().ToLowerCaseNameFromUpperCaseCharacters();
                    xop.SetBoundAttributeValue(optv, name: name);

                    actual = xop.ToString();
                    if (Debugger.IsAttached) actual.ToClipboardExpected();
                    expected = @"
<xop opid=""[OPTViewImplId.Settings]"" optb=""[OPTButtonImpl]"" optv=""[OPTViewImpl]"" />";

                    Assert.AreEqual(
                        expected: expected.NormalizeResult(),
                        actual: actual.NormalizeResult(),
                        message: "Expecting both participants on the original XOP."
                    );
                    Assert.AreSame(
                        expected: optv,
                        actual: (xop.Attribute(name) as XBoundAttribute)?.Tag
                    );

                    // The original mapping must survive without replacement.
                    Assert.AreEqual(
                        expected: 0,
                        actual: modifications,
                        message: "An identical mapping must not request replacement."
                    );
                    Assert.AreEqual(
                        expected: 1,
                        actual: changes.Count,
                        message: "The initial addition must remain the only mutation."
                    );

                    Assert.AreSame(
                        expected: originalBinding,
                        actual: xop.Attribute(nameof(StdOnePageXAttributeName.opid))
                    );
                    Assert.AreSame(
                        expected: xop,
                        actual: dkl[opid]
                    );
                    Assert.AreEqual(
                        expected: opid,
                        actual: dkl[xop]
                    );
                    Assert.AreEqual(
                        expected: 1,
                        actual: dkl.Count
                    );
                    Assert.AreEqual(
                        expected: 1,
                        actual: dkl.EnumKeys.Count
                    );
                }

                void onBeforeModifyMapping(object? sender, BeforeModifyMappingCancelEventArgs e)
                    => modifications++;

                void onCollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
                    => changes.Add(e.Action);
            }
            async Task subtest_DualKeyLookupIgnore_PreservesOPIDWithoutDKLMapping()
            {
                Framework.Model.RemoveAll();
                te.ResetEpoch();

                dkl = new OPDualKeyLookupImpl();
                await dkl.Ready;
                subtest_SetupDKL();
                deck = dkl.XOP;

                Enum apply = ApplyCancel.Apply;
                var changes = new List<NotifyCollectionChangedAction>();
                using (this.WithOnDispose(
                    onInit: (sender, e) => dkl.CollectionChanged += onCollectionChanged,
                    onDispose: (sender, e) => dkl.CollectionChanged -= onCollectionChanged))
                {
                    // Two separate buttons can declare Apply in the same deck.
                    var first = new OPTButtonImpl { OnePageId = apply };
                    var second = new OPTButtonImpl { OnePageId = apply };
                    deck.Add(first.XOP, second.XOP);

                    actual = Framework.Model.ToString();
                    if (Debugger.IsAttached) actual.ToClipboardExpected();
                    expected = @"
<model>
  <deck opid=""[OPDualKeyLookupID.0]"" opdkl=""[OPDualKeyLookupImpl]"">
    <xop opid=""[ApplyCancel.Apply]"" optb=""[OPTButtonImpl]"" />
    <xop opid=""[ApplyCancel.Apply]"" optb=""[OPTButtonImpl]"" />
  </deck>
</model>";

                    Assert.AreEqual(
                        expected: expected.NormalizeResult(),
                        actual: actual.NormalizeResult(),
                        message: "Expecting two independent Apply buttons on the same deck."
                    );
                    Assert.AreNotSame(
                        notExpected: first.XOP,
                        actual: second.XOP
                    );
                    foreach (var button in new[] { first, second })
                    {
                        Assert.AreSame(
                            expected: deck,
                            actual: button.XOP.Parent
                        );
                        Assert.AreEqual(
                            expected: apply,
                            actual: button.OnePageId
                        );
                        Assert.AreEqual(
                            expected: apply,
                            actual: button.XOP.ToOPID()
                        );
                        Assert.IsFalse(dkl.TryGetValue(button.XOP, out _));
                    }
                    Assert.IsFalse(dkl.TryGetValue(apply, out _));
                    Assert.AreEqual(
                        expected: 0,
                        actual: dkl.EnumKeys.Count
                    );
                    Assert.AreEqual(
                        expected: 0,
                        actual: changes.Count,
                        message: "Direct admission of ignored identities must leave the lookup untouched."
                    );

                    // A third button already owns an indexed automatic identity.
                    var optb = new OPTButtonImpl();
                    var xop = optb.XOP;
                    var originalOPID = optb.OnePageId;
                    Assert.IsTrue(originalOPID.IsAuto());
                    deck.Add(xop);

                    Assert.AreSame(
                        expected: xop,
                        actual: dkl[originalOPID]
                    );
                    Assert.AreEqual(
                        expected: originalOPID,
                        actual: dkl[xop]
                    );

                    // Apply wins arbitration and displaces the temporary mapping.
                    var optv = new OPTViewImpl { OnePageId = apply };
                    xop.SetBoundAttributeValue(
                        optv,
                        name: optv.GetType().ToLowerCaseNameFromUpperCaseCharacters());

                    Assert.AreEqual(
                        expected: apply,
                        actual: xop.ToOPID()
                    );
                    Assert.AreEqual(
                        expected: apply,
                        actual: optb.OnePageId,
                        message: "An ignored identity still participates in Genesis distribution."
                    );
                    Assert.AreEqual(
                        expected: apply,
                        actual: optv.OnePageId
                    );
                    Assert.IsFalse(
                        condition: dkl.TryGetValue(originalOPID, out _),
                        message: "Expecting the superseded automatic mapping to be retired."
                    );
                    Assert.IsFalse(dkl.TryGetValue(xop, out _));
                    Assert.IsFalse(dkl.TryGetValue(apply, out _));
                    Assert.AreEqual(
                        expected: 0,
                        actual: dkl.Count
                    );
                    Assert.AreEqual(
                        expected: 0,
                        actual: dkl.EnumKeys.Count
                    );
                    CollectionAssert.AreEqual(
                        expected: new[] { NotifyCollectionChangedAction.Add, NotifyCollectionChangedAction.Remove },
                        actual: changes,
                        message: "Only the temporary mapping should enter and leave the lookup."
                    );
                }

                void onCollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
                    => changes.Add(e.Action);
            }
#if false && ABSTRACT
            A SasQuatch DeckHost can serve several UI instances over shared data.
            Each window has a deck. An OPID is a key, never a position in the model.
            The host binds one dictionary to its XOP. The final Settings lookup
            belongs to the selected deck's DKL. No global Brisk path is required.
#endif
#if DECK_HOST_SOURCE
            async Task subtest_DeckHost_DistinguishesDeckScopedSettings()
            {
                Framework.Model.RemoveAll();
                te.ResetEpoch();
                var host = new OPDeckHostImpl();
                var deck42 = new OPDeckImpl();
                var deck7 = new OPDeckImpl();
                await Task.WhenAll(host.Ready, deck42.Ready, deck7.Ready);

                var decks = host.XOP.To<Dictionary<Enum, IOnePageDeck>>();
                Assert.IsNotNull(decks);
                Assert.AreSame(
                    expected: host.Decks,
                    actual: decks
                );

                deck42.XOP.WithCustomAutoId<OPDeckId>(42);
                deck7.XOP.WithCustomAutoId<OPDeckId>(7);
                host.AdoptDeck(deck42);
                Framework.Model.Add(host.XOP);
                host.XOP.Add(deck7.XOP);
                Assert.AreSame(
                    expected: deck42,
                    actual: host.Deck
                );
                Assert.AreEqual(
                    expected: 2,
                    actual: decks.Count
                );
                Assert.AreSame(
                    expected: deck42,
                    actual: decks[(OPDeckId)42]
                );
                Assert.AreSame(
                    expected: deck7,
                    actual: decks[(OPDeckId)7]
                );

                var settings42 = new OPTViewImpl { OnePageId = OPTViewImplId.Settings };
                var settings7 = new OPTViewImpl { OnePageId = OPTViewImplId.Settings };
                await Task.WhenAll(settings42.Ready, settings7.Ready);
                deck42.XOP.Add(settings42.XOP);
                deck7.XOP.Add(settings7.XOP);
                Assert.AreSame(
                    expected: settings42.XOP,
                    actual: decks[(OPDeckId)42].DKL![OPTViewImplId.Settings]
                );
                Assert.AreSame(
                    expected: settings7.XOP,
                    actual: decks[(OPDeckId)7].DKL![OPTViewImplId.Settings]
                );

                deck42.XOP.Remove();
                Assert.IsFalse(decks.ContainsKey((OPDeckId)42));
                Assert.AreSame(
                    expected: settings7.XOP,
                    actual: decks[(OPDeckId)7].DKL![OPTViewImplId.Settings]
                );

                deck7.XOP.Remove();
                Assert.AreEqual(
                    expected: 0,
                    actual: decks.Count
                );
                Assert.AreSame(
                    expected: Framework.Model,
                    actual: host.XOP.Parent
                );

                // The host can receive a later request after the last visible window closes.
                var reopened = new OPDeckImpl();
                await reopened.Ready;
                reopened.XOP.WithCustomAutoId<OPDeckId>(42);
                host.AdoptDeck(reopened);
                Assert.AreSame(
                    expected: reopened,
                    actual: decks[(OPDeckId)42]
                );
                Assert.AreSame(
                    expected: reopened,
                    actual: host.Deck
                );

                Framework.Model.RemoveAll();
                Assert.AreEqual(
                    expected: 0,
                    actual: decks.Count
                );
                Assert.AreSame(
                    expected: decks,
                    actual: host.XOP.To<Dictionary<Enum, IOnePageDeck>>()
                );
            }
#endif
            #endregion S U B T E S T S
        }

    }
}
