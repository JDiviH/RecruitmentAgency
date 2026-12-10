using System;
using System.Drawing;
using System.Windows.Forms;

namespace RecruitmentAgency
{
    // 1. Окно подробной карточки (по двойному клику на строку)
    public class DetailsForm : Form
    {
        public DetailsForm(string title, string content)
        {
            this.Text = title;
            this.Size = new Size(520, 400);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Font = new Font("Segoe UI", 10f);

            var txt = new TextBox
            {
                Multiline = true,
                ReadOnly = true,
                ScrollBars = ScrollBars.Vertical,
                Dock = DockStyle.Fill,
                Text = content,
                BackColor = Color.White,
                Padding = new Padding(10)
            };

            var bottom = new Panel { Dock = DockStyle.Bottom, Height = 50 };
            var btnClose = new Button { Text = "Закрыть", Width = 110, Height = 32, Left = 385, Top = 9 };
            btnClose.Click += (s, e) => this.Close();
            bottom.Controls.Add(btnClose);

            this.Controls.Add(txt);
            this.Controls.Add(bottom);
        }
    }

    // 2. Окно добавления работодателя
    public class EmployerForm : Form
    {
        private TextBox txtName, txtContact;

        public EmployerForm()
        {
            this.Text = "Новый работодатель";
            this.Size = new Size(430, 230);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Font = new Font("Segoe UI", 9.5f);

            this.Controls.Add(new Label { Text = "Название организации:", Left = 15, Top = 20, AutoSize = true });
            txtName = new TextBox { Left = 15, Top = 43, Width = 380 };

            this.Controls.Add(new Label { Text = "Контактные данные (адрес, телефон, email):", Left = 15, Top = 78, AutoSize = true });
            txtContact = new TextBox { Left = 15, Top = 101, Width = 380 };

            var btnSave = new Button { Text = "Сохранить", Left = 205, Top = 145, Width = 90, Height = 30 };
            var btnCancel = new Button { Text = "Отмена", Left = 305, Top = 145, Width = 90, Height = 30 };

            btnSave.Click += (s, e) =>
            {
                var emp = new Employer { CompanyName = txtName.Text.Trim(), ContactInfo = txtContact.Text.Trim() };
                if (!emp.Validate(out string err))
                {
                    MessageBox.Show(err, "Ошибка проверки данных", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                Database.AddEmployer(emp);
                this.DialogResult = DialogResult.OK;
            };
            btnCancel.Click += (s, e) => this.DialogResult = DialogResult.Cancel;

            this.Controls.AddRange(new Control[] { txtName, txtContact, btnSave, btnCancel });
        }
    }

    // 3. Окно добавления соискателя
    public class ApplicantForm : Form
    {
        private TextBox txtFio, txtContact;
        private NumericUpDown numAge;

        public ApplicantForm()
        {
            this.Text = "Новый соискатель";
            this.Size = new Size(430, 285);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Font = new Font("Segoe UI", 9.5f);

            this.Controls.Add(new Label { Text = "ФИО соискателя:", Left = 15, Top = 18, AutoSize = true });
            txtFio = new TextBox { Left = 15, Top = 41, Width = 380 };

            this.Controls.Add(new Label { Text = "Возраст (от 18 до 65 лет):", Left = 15, Top = 75, AutoSize = true });
            numAge = new NumericUpDown { Left = 15, Top = 98, Width = 120, Minimum = 0, Maximum = 120, Value = 25 };

            this.Controls.Add(new Label { Text = "Контактные данные (телефон, email):", Left = 15, Top = 132, AutoSize = true });
            txtContact = new TextBox { Left = 15, Top = 155, Width = 380 };

            var btnSave = new Button { Text = "Сохранить", Left = 205, Top = 200, Width = 90, Height = 30 };
            var btnCancel = new Button { Text = "Отмена", Left = 305, Top = 200, Width = 90, Height = 30 };

            btnSave.Click += (s, e) =>
            {
                var app = new Applicant
                {
                    FullName = txtFio.Text.Trim(),
                    Age = (int)numAge.Value,
                    ContactInfo = txtContact.Text.Trim()
                };
                if (!app.Validate(out string err))
                {
                    MessageBox.Show(err, "Ошибка проверки данных", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                Database.AddApplicant(app);
                this.DialogResult = DialogResult.OK;
            };
            btnCancel.Click += (s, e) => this.DialogResult = DialogResult.Cancel;

            this.Controls.AddRange(new Control[] { txtFio, numAge, txtContact, btnSave, btnCancel });
        }
    }

    // 4. Окно добавления / редактирования ВАКАНСИИ
    public class VacancyForm : Form
    {
        private ComboBox cmbEmployer, cmbEducation, cmbSchedule;
        private TextBox txtPosition, txtRequirements;
        private NumericUpDown numExp, numSalary;
        private readonly Vacancy? _editing;

        public VacancyForm(Vacancy? existing = null)
        {
            _editing = existing;
            this.Text = existing == null ? "Добавление вакансии" : "Редактирование вакансии";
            this.Size = new Size(460, 455);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Font = new Font("Segoe UI", 9.5f);

            this.Controls.Add(new Label { Text = "Работодатель:", Left = 15, Top = 15, AutoSize = true });
            cmbEmployer = new ComboBox { Left = 15, Top = 38, Width = 320, DropDownStyle = ComboBoxStyle.DropDownList };
            var btnNewEmp = new Button { Text = "+ Новый", Left = 342, Top = 37, Width = 85, Height = 26 };
            btnNewEmp.Click += (s, e) =>
            {
                using var f = new EmployerForm();
                if (f.ShowDialog() == DialogResult.OK) LoadEmployers();
            };

            this.Controls.Add(new Label { Text = "Должность:", Left = 15, Top = 72, AutoSize = true });
            txtPosition = new TextBox { Left = 15, Top = 95, Width = 412 };

            this.Controls.Add(new Label { Text = "Требования к кандидату:", Left = 15, Top = 128, AutoSize = true });
            txtRequirements = new TextBox { Left = 15, Top = 151, Width = 412, Height = 55, Multiline = true };

            this.Controls.Add(new Label { Text = "Требуемый опыт (лет):", Left = 15, Top = 216, AutoSize = true });
            numExp = new NumericUpDown { Left = 15, Top = 239, Width = 180, Minimum = 0, Maximum = 50 };

            this.Controls.Add(new Label { Text = "Заработная плата (руб.):", Left = 225, Top = 216, AutoSize = true });
            numSalary = new NumericUpDown { Left = 225, Top = 239, Width = 202, Minimum = -10000, Maximum = 2000000, Increment = 5000, Value = 70000 };

            this.Controls.Add(new Label { Text = "Образование:", Left = 15, Top = 274, AutoSize = true });
            cmbEducation = new ComboBox { Left = 15, Top = 297, Width = 195, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbEducation.Items.AddRange(new object[] { "Высшее", "Среднее профессиональное", "Неполное высшее", "Не требуется" });
            cmbEducation.SelectedIndex = 0;

            this.Controls.Add(new Label { Text = "График работы:", Left = 225, Top = 274, AutoSize = true });
            cmbSchedule = new ComboBox { Left = 225, Top = 297, Width = 202, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbSchedule.Items.AddRange(new object[] { "Полный день", "Удалённая работа", "Гибкий график", "Сменный график" });
            cmbSchedule.SelectedIndex = 0;

            var btnSave = new Button { Text = "Сохранить", Left = 237, Top = 360, Width = 90, Height = 32 };
            var btnCancel = new Button { Text = "Отмена", Left = 337, Top = 360, Width = 90, Height = 32 };

            btnSave.Click += SaveClick;
            btnCancel.Click += (s, e) => this.DialogResult = DialogResult.Cancel;

            this.Controls.AddRange(new Control[] {
                cmbEmployer, btnNewEmp, txtPosition, txtRequirements,
                numExp, numSalary, cmbEducation, cmbSchedule, btnSave, btnCancel
            });

            LoadEmployers();

            if (_editing != null)
            {
                cmbEmployer.SelectedValue = _editing.EmployerId;
                txtPosition.Text = _editing.Position;
                txtRequirements.Text = _editing.Requirements;
                numExp.Value = _editing.RequiredExperience;
                numSalary.Value = _editing.Salary;
                cmbEducation.Text = _editing.Education;
                cmbSchedule.Text = _editing.Schedule;
            }
        }

        private void LoadEmployers()
        {
            cmbEmployer.DataSource = Database.GetEmployers();
            cmbEmployer.DisplayMember = "CompanyName";
            cmbEmployer.ValueMember = "Id";
        }

        private void SaveClick(object? sender, EventArgs e)
        {
            int empId = cmbEmployer.SelectedValue is int id ? id : 0;
            var v = new Vacancy
            {
                Id = _editing?.Id ?? 0,
                EmployerId = empId,
                Position = txtPosition.Text.Trim(),
                Requirements = txtRequirements.Text.Trim(),
                RequiredExperience = (int)numExp.Value,
                Education = cmbEducation.Text,
                Salary = numSalary.Value,
                Schedule = cmbSchedule.Text
            };

            if (!v.Validate(out string err))
            {
                MessageBox.Show(err, "Ошибка проверки данных", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (_editing == null) Database.AddVacancy(v);
            else Database.UpdateVacancy(v);

            this.DialogResult = DialogResult.OK;
        }
    }

    // 5. Окно добавления / редактирования РЕЗЮМЕ
    public class ResumeForm : Form
    {
        private ComboBox cmbApplicant, cmbEducation;
        private TextBox txtPosition, txtSpecialty, txtSkills;
        private NumericUpDown numExp, numSalary;
        private readonly Resume? _editing;

        public ResumeForm(Resume? existing = null)
        {
            _editing = existing;
            this.Text = existing == null ? "Добавление резюме" : "Редактирование резюме";
            this.Size = new Size(460, 470);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Font = new Font("Segoe UI", 9.5f);

            this.Controls.Add(new Label { Text = "Соискатель:", Left = 15, Top = 15, AutoSize = true });
            cmbApplicant = new ComboBox { Left = 15, Top = 38, Width = 320, DropDownStyle = ComboBoxStyle.DropDownList };
            var btnNewApp = new Button { Text = "+ Новый", Left = 342, Top = 37, Width = 85, Height = 26 };
            btnNewApp.Click += (s, e) =>
            {
                using var f = new ApplicantForm();
                if (f.ShowDialog() == DialogResult.OK) LoadApplicants();
            };

            this.Controls.Add(new Label { Text = "Желаемая должность:", Left = 15, Top = 72, AutoSize = true });
            txtPosition = new TextBox { Left = 15, Top = 95, Width = 412 };

            this.Controls.Add(new Label { Text = "Образование:", Left = 15, Top = 128, AutoSize = true });
            cmbEducation = new ComboBox { Left = 15, Top = 151, Width = 195, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbEducation.Items.AddRange(new object[] { "Высшее", "Среднее профессиональное", "Неполное высшее" });
            cmbEducation.SelectedIndex = 0;

            this.Controls.Add(new Label { Text = "Специальность:", Left = 225, Top = 128, AutoSize = true });
            txtSpecialty = new TextBox { Left = 225, Top = 151, Width = 202 };

            this.Controls.Add(new Label { Text = "Опыт работы (лет):", Left = 15, Top = 186, AutoSize = true });
            numExp = new NumericUpDown { Left = 15, Top = 209, Width = 180, Minimum = 0, Maximum = 50 };

            this.Controls.Add(new Label { Text = "Желаемая зарплата (руб.):", Left = 225, Top = 186, AutoSize = true });
            numSalary = new NumericUpDown { Left = 225, Top = 209, Width = 202, Minimum = -10000, Maximum = 2000000, Increment = 5000, Value = 75000 };

            this.Controls.Add(new Label { Text = "Профессиональные навыки:", Left = 15, Top = 244, AutoSize = true });
            txtSkills = new TextBox { Left = 15, Top = 267, Width = 412, Height = 65, Multiline = true };

            var btnSave = new Button { Text = "Сохранить", Left = 237, Top = 370, Width = 90, Height = 32 };
            var btnCancel = new Button { Text = "Отмена", Left = 337, Top = 370, Width = 90, Height = 32 };

            btnSave.Click += SaveClick;
            btnCancel.Click += (s, e) => this.DialogResult = DialogResult.Cancel;

            this.Controls.AddRange(new Control[] {
                cmbApplicant, btnNewApp, txtPosition, cmbEducation,
                txtSpecialty, numExp, numSalary, txtSkills, btnSave, btnCancel
            });

            LoadApplicants();

            if (_editing != null)
            {
                cmbApplicant.SelectedValue = _editing.ApplicantId;
                txtPosition.Text = _editing.DesiredPosition;
                cmbEducation.Text = _editing.Education;
                txtSpecialty.Text = _editing.Specialty;
                numExp.Value = _editing.WorkExperience;
                numSalary.Value = _editing.DesiredSalary;
                txtSkills.Text = _editing.Skills;
            }
        }

        private void LoadApplicants()
        {
            cmbApplicant.DataSource = Database.GetApplicants();
            cmbApplicant.DisplayMember = "FullName";
            cmbApplicant.ValueMember = "Id";
        }

        private void SaveClick(object? sender, EventArgs e)
        {
            int appId = cmbApplicant.SelectedValue is int id ? id : 0;
            var r = new Resume
            {
                Id = _editing?.Id ?? 0,
                ApplicantId = appId,
                DesiredPosition = txtPosition.Text.Trim(),
                Education = cmbEducation.Text,
                Specialty = txtSpecialty.Text.Trim(),
                WorkExperience = (int)numExp.Value,
                Skills = txtSkills.Text.Trim(),
                DesiredSalary = numSalary.Value
            };

            if (!r.Validate(out string err))
            {
                MessageBox.Show(err, "Ошибка проверки данных", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (_editing == null) Database.AddResume(r);
            else Database.UpdateResume(r);

            this.DialogResult = DialogResult.OK;
        }
    }
}