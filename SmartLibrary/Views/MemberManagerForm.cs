using SmartLibrary.Controllers;
using SmartLibrary.Models;

namespace SmartLibrary.Views;

/// <summary>
/// Simple Member Management CRUD form ready for Visual Studio Form Designer.
/// </summary>
public partial class MemberManagerForm : Form
{
    private readonly MemberController _controller = null!;
    private List<Member> _members = [];
    private int? _selectedMemberId;

    // Parameterless constructor for Visual Studio Form Designer
    public MemberManagerForm()
    {
        InitializeComponent();
    }

    public MemberManagerForm(MemberController controller)
    {
        _controller = controller;
        InitializeComponent();
        cmbTypeFilter.SelectedIndex = 0;
        LoadMembers();
        ClearForm();
    }

    private void LoadMembers()
    {
        MemberType? typeFilter = cmbTypeFilter.SelectedIndex switch
        {
            1 => MemberType.Student,
            2 => MemberType.Faculty,
            3 => MemberType.Staff,
            _ => null
        };

        _members = _controller.SearchMembers(txtSearch.Text, typeFilter, chkActiveOnly.Checked);
        dgvMembers.DataSource = _members.Select(m => new
        {
            ID = m.MemberID,
            UniversityID = m.UniversityID,
            Name = m.FullName,
            Type = m.MemberType.ToString(),
            ActiveLoans = _controller.GetActiveLoanCount(m.MemberID),
            Email = m.Email,
            Phone = m.Phone,
            Status = m.IsActive ? "Active" : "Suspended"
        }).ToList();
    }

    private void ClearForm()
    {
        _selectedMemberId = null;
        txtUniversityId.Clear();
        txtFullName.Clear();
        txtEmail.Clear();
        txtPhone.Clear();
        rbStudent.Checked = true;
        chkActive.Checked = true;
        UpdatePolicyLabel();
    }

    private void UpdatePolicyLabel()
    {
        if (_controller == null) return;
        lblPolicy.Text = _controller.GetTierPolicySummary(GetSelectedType());
    }

    private MemberType GetSelectedType()
    {
        if (rbFaculty.Checked) return MemberType.Faculty;
        if (rbStaff.Checked) return MemberType.Staff;
        return MemberType.Student;
    }

    private Member ReadMemberFromForm() => new()
    {
        UniversityID = txtUniversityId.Text.Trim(),
        FullName = txtFullName.Text.Trim(),
        Email = txtEmail.Text.Trim(),
        Phone = txtPhone.Text.Trim(),
        MemberType = GetSelectedType(),
        IsActive = chkActive.Checked
    };

    private void btnAdd_Click(object? sender, EventArgs e)
    {
        var res = _controller.AddMember(ReadMemberFromForm());
        MessageBox.Show(res.Message, "Add Member", MessageBoxButtons.OK, res.Success ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
        if (res.Success)
        {
            LoadMembers();
            ClearForm();
        }
    }

    private void btnUpdate_Click(object? sender, EventArgs e)
    {
        if (!_selectedMemberId.HasValue)
        {
            MessageBox.Show("Click a member row in the table first.", "Update Member", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }
        Member m = ReadMemberFromForm();
        m.MemberID = _selectedMemberId.Value;

        var res = _controller.UpdateMember(m);
        MessageBox.Show(res.Message, "Update Member", MessageBoxButtons.OK, res.Success ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
        if (res.Success) LoadMembers();
    }

    private void btnDelete_Click(object? sender, EventArgs e)
    {
        if (!_selectedMemberId.HasValue)
        {
            MessageBox.Show("Click a member row in the table first.", "Delete Member", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }
        if (MessageBox.Show($"Delete '{txtFullName.Text}'?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
        {
            return;
        }

        var res = _controller.DeleteMember(_selectedMemberId.Value);
        MessageBox.Show(res.Message, "Delete Member", MessageBoxButtons.OK, res.Success ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
        if (res.Success)
        {
            LoadMembers();
            ClearForm();
        }
    }

    private void btnClear_Click(object? sender, EventArgs e)
    {
        ClearForm();
    }

    private void dgvMembers_CellClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0 || e.RowIndex >= _members.Count) return;

        Member m = _members[e.RowIndex];
        _selectedMemberId = m.MemberID;
        txtUniversityId.Text = m.UniversityID;
        txtFullName.Text = m.FullName;
        txtEmail.Text = m.Email;
        txtPhone.Text = m.Phone;
        rbStudent.Checked = m.MemberType == MemberType.Student;
        rbFaculty.Checked = m.MemberType == MemberType.Faculty;
        rbStaff.Checked = m.MemberType == MemberType.Staff;
        chkActive.Checked = m.IsActive;
        UpdatePolicyLabel();
    }

    private void Tier_CheckedChanged(object? sender, EventArgs e)
    {
        UpdatePolicyLabel();
    }

    private void Filter_Changed(object? sender, EventArgs e)
    {
        if (_controller == null) return;
        LoadMembers();
    }
}
