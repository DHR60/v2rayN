using Avalonia.Controls;
using v2rayN.Desktop.Base;

namespace v2rayN.Desktop.Views;

public partial class RoutingRuleDetailsWindow : WindowBase<RoutingRuleDetailsViewModel>
{
    private readonly (Border Card, Control? Connector, Button AddButton)[] _conditionBlocks;

    public RoutingRuleDetailsWindow()
    {
        InitializeComponent();

        _conditionBlocks =
        [
            (cardDomain, null, btnAddDomain),
            (cardIP, connIP, btnAddIP),
            (cardProcess, connProcess, btnAddProcess),
            (cardPort, connPort, btnAddPort),
            (cardNetwork, connNetwork, btnAddNetwork),
            (cardProtocol, connProtocol, btnAddProtocol),
            (cardInboundTag, connInboundTag, btnAddInboundTag),
        ];

        Loaded += Window_Loaded;
        btnCancel.Click += (s, e) => Close();
        clbProtocol.SelectionChanged += ClbProtocol_SelectionChanged;
        clbInboundTag.SelectionChanged += ClbInboundTag_SelectionChanged;

        BindConditionBlockActions();
        txtDomain.TextChanged += (_, _) => UpdateDomainIpAndWarning();
        txtIP.TextChanged += (_, _) => UpdateDomainIpAndWarning();

        cmbOutboundTag.ItemsSource = Global.OutboundTags;
        clbProtocol.ItemsSource = Global.RuleProtocols;
        clbInboundTag.ItemsSource = Global.InboundTags;
        cmbNetwork.ItemsSource = Global.RuleNetworks;
        cmbRuleType.ItemsSource = Utils.GetEnumNames<ERuleType>().AppendEmpty();

        this.WhenActivated(disposables =>
        {
            this.WhenAnyValue(v => v.ViewModel.SelectedSource)
                .KeepNotNull()
                .Subscribe(InitializeData)
                .DisposeWith(disposables);

            this.Bind(ViewModel, vm => vm.Remarks, v => v.txtRemarks.Text).DisposeWith(disposables);
            this.Bind(ViewModel, vm => vm.OutboundTag, v => v.cmbOutboundTag.Text).DisposeWith(disposables);
            this.Bind(ViewModel, vm => vm.Port, v => v.txtPort.Text).DisposeWith(disposables);
            this.Bind(ViewModel, vm => vm.Network, v => v.cmbNetwork.SelectedValue).DisposeWith(disposables);
            this.Bind(ViewModel, vm => vm.Enabled, v => v.togEnabled.IsChecked).DisposeWith(disposables);
            this.Bind(ViewModel, vm => vm.Domain, v => v.txtDomain.Text).DisposeWith(disposables);
            this.Bind(ViewModel, vm => vm.IP, v => v.txtIP.Text).DisposeWith(disposables);
            this.Bind(ViewModel, vm => vm.Process, v => v.txtProcess.Text).DisposeWith(disposables);
            this.Bind(ViewModel, vm => vm.AutoSort, v => v.chkAutoSort.IsChecked).DisposeWith(disposables);
            this.Bind(ViewModel, vm => vm.RuleType, v => v.cmbRuleType.SelectedValue).DisposeWith(disposables);

            this.BindCommand(ViewModel, vm => vm.SelectProfileCmd, v => v.btnSelectProfile).DisposeWith(disposables);
            this.BindCommand(ViewModel, vm => vm.SaveCmd, v => v.btnSave).DisposeWith(disposables);
        });
    }

    private void BindConditionBlockActions()
    {
        btnAddDomain.Click += (_, _) => ShowBlock(cardDomain, txtDomain);
        btnAddIP.Click += (_, _) => ShowBlock(cardIP, txtIP);
        btnAddProcess.Click += (_, _) => ShowBlock(cardProcess, txtProcess);
        btnAddPort.Click += (_, _) => ShowBlock(cardPort, txtPort);
        btnAddNetwork.Click += (_, _) => ShowBlock(cardNetwork, cmbNetwork);
        btnAddProtocol.Click += (_, _) => ShowBlock(cardProtocol, clbProtocol);
        btnAddInboundTag.Click += (_, _) => ShowBlock(cardInboundTag, clbInboundTag);

        btnRemoveDomain.Click += (_, _) =>
        {
            txtDomain.Text = string.Empty;
            if (ViewModel != null)
            {
                ViewModel.Domain = string.Empty;
            }
            HideBlock(cardDomain);
        };
        btnRemoveIP.Click += (_, _) =>
        {
            txtIP.Text = string.Empty;
            if (ViewModel != null)
            {
                ViewModel.IP = string.Empty;
            }
            HideBlock(cardIP);
        };
        btnRemoveProcess.Click += (_, _) =>
        {
            txtProcess.Text = string.Empty;
            if (ViewModel != null)
            {
                ViewModel.Process = string.Empty;
            }
            HideBlock(cardProcess);
        };
        btnRemovePort.Click += (_, _) =>
        {
            txtPort.Text = string.Empty;
            if (ViewModel != null)
            {
                ViewModel.Port = string.Empty;
            }
            HideBlock(cardPort);
        };
        btnRemoveNetwork.Click += (_, _) =>
        {
            cmbNetwork.SelectedValue = null;
            if (ViewModel != null)
            {
                ViewModel.Network = string.Empty;
            }
            HideBlock(cardNetwork);
        };
        btnRemoveProtocol.Click += (_, _) =>
        {
            clbProtocol.SelectedItems?.Clear();
            HideBlock(cardProtocol);
        };
        btnRemoveInboundTag.Click += (_, _) =>
        {
            clbInboundTag.SelectedItems?.Clear();
            HideBlock(cardInboundTag);
        };
    }

    private void ShowBlock(Border card, Control focusTarget)
    {
        card.IsVisible = true;
        RefreshBlockLayout();
        focusTarget.Focus();
    }

    private void HideBlock(Border card)
    {
        card.IsVisible = false;
        RefreshBlockLayout();
    }

    private void RefreshBlockLayout()
    {
        var anyVisible = false;
        var allVisible = true;

        foreach (var (card, connector, addButton) in _conditionBlocks)
        {
            var visible = card.IsVisible;
            if (connector != null)
            {
                connector.IsVisible = visible && anyVisible;
            }
            addButton.IsVisible = !visible;
            anyVisible |= visible;
            allVisible &= visible;
        }

        pnlEmptyConditions.IsVisible = !anyVisible;
        pnlAddCondition.IsVisible = !allVisible;
        UpdateDomainIpAndWarning();
    }

    private void UpdateDomainIpAndWarning()
    {
        pnlDomainIpAndWarning.IsVisible = cardDomain.IsVisible
            && cardIP.IsVisible
            && !string.IsNullOrWhiteSpace(txtDomain.Text)
            && !string.IsNullOrWhiteSpace(txtIP.Text);
    }

    private void InitializeData(RulesItem rulesItem)
    {
        if (rulesItem.Id.IsNotEmpty())
        {
            rulesItem.Protocol?.ForEach(it =>
            {
                clbProtocol?.SelectedItems?.Add(it);
            });
            rulesItem.InboundTag?.ForEach(it =>
            {
                clbInboundTag?.SelectedItems?.Add(it);
            });
        }

        var hasDomain = rulesItem.Domain is { Count: > 0 };
        var hasIP = rulesItem.Ip is { Count: > 0 };
        var hasProcess = rulesItem.Process is { Count: > 0 };
        var hasPort = rulesItem.Port.IsNotEmpty();
        var hasNetwork = rulesItem.Network.IsNotEmpty();
        var hasProtocol = rulesItem.Protocol is { Count: > 0 };
        var hasInboundTag = rulesItem.InboundTag is { Count: > 0 };

        var hasAny = hasDomain || hasIP || hasProcess || hasPort || hasNetwork || hasProtocol || hasInboundTag;

        cardDomain.IsVisible = hasDomain || !hasAny;
        cardIP.IsVisible = hasIP;
        cardProcess.IsVisible = hasProcess;
        cardPort.IsVisible = hasPort;
        cardNetwork.IsVisible = hasNetwork;
        cardProtocol.IsVisible = hasProtocol;
        cardInboundTag.IsVisible = hasInboundTag;

        RefreshBlockLayout();
    }

    private void Window_Loaded(object? sender, RoutedEventArgs e)
    {
        txtRemarks.Focus();
    }

    private void ClbProtocol_SelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        if (ViewModel != null)
        {
            ViewModel.ProtocolItems = clbProtocol.SelectedItems.Cast<string>().ToList();
        }
    }

    private void ClbInboundTag_SelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        if (ViewModel != null)
        {
            ViewModel.InboundTagItems = clbInboundTag.SelectedItems.Cast<string>().ToList();
        }
    }

    private void linkRuleobjectDoc_Click(object? sender, RoutedEventArgs e)
    {
        ProcUtils.ProcessStart("https://xtls.github.io/config/routing.html#ruleobject");
    }
}
