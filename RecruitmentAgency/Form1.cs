using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace RecruitmentAgency
{
    public partial class Form1 : Form
    {
        // Главные элементы интерфейса
        private TabControl tabControl = null!;

        // Вкладка 1: Вакансии
        private DataGridView dgvVacancies = null!;
        private TextBox txtVacPos = null!;
        private NumericUpDown numVacSalary = null!;
        private ComboBox cmbVacSchedule = null!;

        // Вкладка 2: Резюме
        private DataGridView dgvResumes = null!;
        private TextBox txtResPos = null!;
        private ComboBox cmbResEdu = null!;
        private NumericUpDown numResExp = null!;
        private TextBox txtResSkill = null!;

        // Вкладка 3: Работодатели
        private DataGridView dgvEmployers = null!;

        // Вкладка 4: Соискатели
        private DataGridView dgvApplicants = null!;

        public Form1()
        {
            InitializeComponent();
            BuildInterface();
            this.Load += (s, e) => LoadAllData();
        }

        // Построение всего интерфейса главного окна
        private void BuildInterface()
        {
            this.Text = "АИС «Кадровое агентство»";
            this.Size = new Size(1080, 640);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Font = new Font("Segoe UI", 9.5f);

            tabControl = new TabControl { Dock = DockStyle.Fill };

            var tabVac = new TabPage("Вакансии");
            var tabRes = new TabPage("Резюме соискателей");
            var tabEmp = new TabPage("Работодатели");
            var tabApp = new TabPage("Соискатели");

            BuildVacanciesTab(tabVac);
            BuildResumesTab(tabRes);
            BuildEmployersTab(tabEmp);
            BuildApplicantsTab(tabApp);
            SetupGridFormatting();

            tabControl.TabPages.AddRange(new[] { tabVac, tabRes, tabEmp, tabApp });
            this.Controls.Add(tabControl);
        }

        // 1. Вкладка ВАКАНСИИ
        private void BuildVacanciesTab(TabPage tab)
        {
            var topPanel = new Panel { Dock = DockStyle.Top, Height = 55, Padding = new Padding(8) };

            topPanel.Controls.Add(new Label { Text = "Должность:", Left = 10, Top = 18, AutoSize = true });
            txtVacPos = new TextBox { Left = 90, Top = 14, Width = 160 };

            topPanel.Controls.Add(new Label { Text = "З/п от:", Left = 265, Top = 18, AutoSize = true });
            numVacSalary = new NumericUpDown { Left = 315, Top = 14, Width = 100, Maximum = 1000000, Increment = 5000 };

            topPanel.Controls.Add(new Label { Text = "График:", Left = 430, Top = 18, AutoSize = true });
            cmbVacSchedule = new ComboBox { Left = 485, Top = 14, Width = 145, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbVacSchedule.Items.AddRange(new object[] { "Все", "Полный день", "Удалённая работа", "Гибкий график", "Сменный график" });
            cmbVacSchedule.SelectedIndex = 0;

            var btnSearch = new Button { Text = "Найти", Left = 645, Top = 13, Width = 85, Height = 28 };
            btnSearch.Click += (s, e) => FilterVacancies();

            var btnReset = new Button { Text = "Сбросить", Left = 738, Top = 13, Width = 85, Height = 28 };
            btnReset.Click += (s, e) =>
            {
                txtVacPos.Clear();
                numVacSalary.Value = 0;
                cmbVacSchedule.SelectedIndex = 0;
                FilterVacancies();
            };

            topPanel.Controls.AddRange(new Control[] { txtVacPos, numVacSalary, cmbVacSchedule, btnSearch, btnReset });

            var bottomPanel = new Panel { Dock = DockStyle.Bottom, Height = 52, Padding = new Padding(8) };

            var btnAdd = new Button { Text = "Добавить вакансию", Left = 10, Top = 10, Width = 155, Height = 32 };
            btnAdd.Click += (s, e) =>
            {
                using var f = new VacancyForm();
                if (f.ShowDialog() == DialogResult.OK) LoadAllData();
            };

            var btnEdit = new Button { Text = "Редактировать", Left = 173, Top = 10, Width = 125, Height = 32 };
            btnEdit.Click += (s, e) => EditSelectedVacancy();

            var btnDel = new Button { Text = "Удалить", Left = 306, Top = 10, Width = 100, Height = 32 };
            btnDel.Click += (s, e) => DeleteSelectedVacancy();

            var btnCard = new Button { Text = "Подробная карточка", Left = 414, Top = 10, Width = 160, Height = 32 };
            btnCard.Click += (s, e) => ShowVacancyDetails();

            var btnMatch = new Button
            {
                Text = "Подобрать кандидатов",
                Left = 582,
                Top = 10,
                Width = 185,
                Height = 32,
                BackColor = Color.FromArgb(220, 235, 252)
            };
            btnMatch.Click += (s, e) => MatchCandidates();

            bottomPanel.Controls.AddRange(new Control[] { btnAdd, btnEdit, btnDel, btnCard, btnMatch });

            dgvVacancies = CreateGrid();
            dgvVacancies.CellDoubleClick += (s, e) => { if (e.RowIndex >= 0) ShowVacancyDetails(); };

            tab.Controls.Add(dgvVacancies);
            tab.Controls.Add(topPanel);
            tab.Controls.Add(bottomPanel);
        }

        // 2. Вкладка РЕЗЮМЕ
        private void BuildResumesTab(TabPage tab)
        {
            var topPanel = new Panel { Dock = DockStyle.Top, Height = 55, Padding = new Padding(8) };

            topPanel.Controls.Add(new Label { Text = "Должность:", Left = 10, Top = 18, AutoSize = true });
            txtResPos = new TextBox { Left = 90, Top = 14, Width = 135 };

            topPanel.Controls.Add(new Label { Text = "Образование:", Left = 235, Top = 18, AutoSize = true });
            cmbResEdu = new ComboBox { Left = 325, Top = 14, Width = 145, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbResEdu.Items.AddRange(new object[] { "Все", "Высшее", "Среднее профессиональное", "Неполное высшее" });
            cmbResEdu.SelectedIndex = 0;

            topPanel.Controls.Add(new Label { Text = "Опыт от:", Left = 480, Top = 18, AutoSize = true });
            numResExp = new NumericUpDown { Left = 540, Top = 14, Width = 55, Maximum = 50 };

            topPanel.Controls.Add(new Label { Text = "Навыки:", Left = 605, Top = 18, AutoSize = true });
            txtResSkill = new TextBox { Left = 665, Top = 14, Width = 120 };

            var btnSearch = new Button { Text = "Найти", Left = 795, Top = 13, Width = 80, Height = 28 };
            btnSearch.Click += (s, e) => FilterResumes();

            var btnReset = new Button { Text = "Сбросить", Left = 882, Top = 13, Width = 85, Height = 28 };
            btnReset.Click += (s, e) =>
            {
                txtResPos.Clear();
                cmbResEdu.SelectedIndex = 0;
                numResExp.Value = 0;
                txtResSkill.Clear();
                FilterResumes();
            };

            topPanel.Controls.AddRange(new Control[] { txtResPos, cmbResEdu, numResExp, txtResSkill, btnSearch, btnReset });

            var bottomPanel = new Panel { Dock = DockStyle.Bottom, Height = 52, Padding = new Padding(8) };

            var btnAdd = new Button { Text = "Добавить резюме", Left = 10, Top = 10, Width = 145, Height = 32 };
            btnAdd.Click += (s, e) =>
            {
                using var f = new ResumeForm();
                if (f.ShowDialog() == DialogResult.OK) LoadAllData();
            };

            var btnEdit = new Button { Text = "Редактировать", Left = 163, Top = 10, Width = 125, Height = 32 };
            btnEdit.Click += (s, e) => EditSelectedResume();

            var btnDel = new Button { Text = "Удалить", Left = 296, Top = 10, Width = 100, Height = 32 };
            btnDel.Click += (s, e) => DeleteSelectedResume();

            var btnCard = new Button { Text = "Подробная карточка", Left = 404, Top = 10, Width = 160, Height = 32 };
            btnCard.Click += (s, e) => ShowResumeDetails();

            bottomPanel.Controls.AddRange(new Control[] { btnAdd, btnEdit, btnDel, btnCard });

            dgvResumes = CreateGrid();
            dgvResumes.CellDoubleClick += (s, e) => { if (e.RowIndex >= 0) ShowResumeDetails(); };

            tab.Controls.Add(dgvResumes);
            tab.Controls.Add(topPanel);
            tab.Controls.Add(bottomPanel);
        }

        // 3. Вкладка РАБОТОДАТЕЛИ
        private void BuildEmployersTab(TabPage tab)
        {
            var bottomPanel = new Panel { Dock = DockStyle.Bottom, Height = 52, Padding = new Padding(8) };

            var btnAdd = new Button { Text = "Добавить работодателя", Left = 10, Top = 10, Width = 180, Height = 32 };
            btnAdd.Click += (s, e) =>
            {
                using var f = new EmployerForm();
                if (f.ShowDialog() == DialogResult.OK) LoadAllData();
            };

            var btnDel = new Button { Text = "Удалить работодателя", Left = 198, Top = 10, Width = 175, Height = 32 };
            btnDel.Click += (s, e) =>
            {
                if (dgvEmployers.CurrentRow?.DataBoundItem is Employer emp)
                {
                    if (MessageBox.Show($"Удалить «{emp.CompanyName}» и все его вакансии?", "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                    {
                        Database.DeleteEmployer(emp.Id);
                        LoadAllData();
                    }
                }
            };
            bottomPanel.Controls.AddRange(new Control[] { btnAdd, btnDel });

            dgvEmployers = CreateGrid();
            tab.Controls.Add(dgvEmployers);
            tab.Controls.Add(bottomPanel);
        }

        // 4. Вкладка СОИСКАТЕЛИ
        private void BuildApplicantsTab(TabPage tab)
        {
            var bottomPanel = new Panel { Dock = DockStyle.Bottom, Height = 52, Padding = new Padding(8) };

            var btnAdd = new Button { Text = "Добавить соискателя", Left = 10, Top = 10, Width = 170, Height = 32 };
            btnAdd.Click += (s, e) =>
            {
                using var f = new ApplicantForm();
                if (f.ShowDialog() == DialogResult.OK) LoadAllData();
            };

            var btnDel = new Button { Text = "Удалить соискателя", Left = 188, Top = 10, Width = 165, Height = 32 };
            btnDel.Click += (s, e) =>
            {
                if (dgvApplicants.CurrentRow?.DataBoundItem is Applicant app)
                {
                    if (MessageBox.Show($"Удалить соискателя «{app.FullName}» и его резюме?", "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                    {
                        Database.DeleteApplicant(app.Id);
                        LoadAllData();
                    }
                }
            };
            bottomPanel.Controls.AddRange(new Control[] { btnAdd, btnDel });

            dgvApplicants = CreateGrid();
            tab.Controls.Add(dgvApplicants);
            tab.Controls.Add(bottomPanel);
        }

        // Общий стиль таблиц
        private DataGridView CreateGrid()
        {
            return new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.White,
                RowHeadersVisible = false
            };
        }

        // Настройка заголовков и ширины колонок
        private void SetupGridFormatting()
        {
            dgvVacancies.DataBindingComplete += (s, e) =>
            {
                if (dgvVacancies.Columns["Id"] is DataGridViewColumn cId) cId.FillWeight = 35;
                if (dgvVacancies.Columns["EmployerId"] is DataGridViewColumn cEmp) cEmp.Visible = false;
                if (dgvVacancies.Columns["ContactInfo"] is DataGridViewColumn cCont) cCont.Visible = false;
                if (dgvVacancies.Columns["CompanyName"] is DataGridViewColumn cComp) cComp.HeaderText = "Работодатель";
                if (dgvVacancies.Columns["Position"] is DataGridViewColumn cPos) cPos.HeaderText = "Должность";
                if (dgvVacancies.Columns["Requirements"] is DataGridViewColumn cReq) cReq.HeaderText = "Требования";
                if (dgvVacancies.Columns["RequiredExperience"] is DataGridViewColumn cExp) cExp.HeaderText = "Опыт (лет)";
                if (dgvVacancies.Columns["Education"] is DataGridViewColumn cEdu) cEdu.HeaderText = "Образование";
                if (dgvVacancies.Columns["Salary"] is DataGridViewColumn cSal) cSal.HeaderText = "Зарплата (руб.)";
                if (dgvVacancies.Columns["Schedule"] is DataGridViewColumn cSch) cSch.HeaderText = "График";
            };

            dgvResumes.DataBindingComplete += (s, e) =>
            {
                if (dgvResumes.Columns["Id"] is DataGridViewColumn cId) cId.FillWeight = 35;
                if (dgvResumes.Columns["ApplicantId"] is DataGridViewColumn cApp) cApp.Visible = false;
                if (dgvResumes.Columns["ContactInfo"] is DataGridViewColumn cCont) cCont.Visible = false;
                if (dgvResumes.Columns["FullName"] is DataGridViewColumn cName) cName.HeaderText = "ФИО соискателя";
                if (dgvResumes.Columns["Age"] is DataGridViewColumn cAge) cAge.HeaderText = "Возраст";
                if (dgvResumes.Columns["DesiredPosition"] is DataGridViewColumn cPos) cPos.HeaderText = "Желаемая должность";
                if (dgvResumes.Columns["Education"] is DataGridViewColumn cEdu) cEdu.HeaderText = "Образование";
                if (dgvResumes.Columns["Specialty"] is DataGridViewColumn cSpec) cSpec.HeaderText = "Специальность";
                if (dgvResumes.Columns["WorkExperience"] is DataGridViewColumn cExp) cExp.HeaderText = "Опыт (лет)";
                if (dgvResumes.Columns["Skills"] is DataGridViewColumn cSk) cSk.HeaderText = "Навыки";
                if (dgvResumes.Columns["DesiredSalary"] is DataGridViewColumn cSal) cSal.HeaderText = "Ожидаемая з/п";
            };

            dgvEmployers.DataBindingComplete += (s, e) =>
            {
                if (dgvEmployers.Columns["Id"] is DataGridViewColumn cId) cId.FillWeight = 30;
                if (dgvEmployers.Columns["CompanyName"] is DataGridViewColumn cComp) cComp.HeaderText = "Организация";
                if (dgvEmployers.Columns["ContactInfo"] is DataGridViewColumn cCont) cCont.HeaderText = "Контактные данные";
            };

            dgvApplicants.DataBindingComplete += (s, e) =>
            {
                if (dgvApplicants.Columns["Id"] is DataGridViewColumn cId) cId.FillWeight = 30;
                if (dgvApplicants.Columns["FullName"] is DataGridViewColumn cName) cName.HeaderText = "ФИО";
                if (dgvApplicants.Columns["Age"] is DataGridViewColumn cAge) cAge.HeaderText = "Возраст";
                if (dgvApplicants.Columns["ContactInfo"] is DataGridViewColumn cCont) cCont.HeaderText = "Контакты";
            };
        }

        private void LoadAllData()
        {
            dgvVacancies.DataSource = Database.SearchVacancies();
            dgvResumes.DataSource = Database.SearchResumes();
            dgvEmployers.DataSource = Database.GetEmployers();
            dgvApplicants.DataSource = Database.GetApplicants();
        }

        private void FilterVacancies()
        {
            var list = Database.SearchVacancies(txtVacPos.Text, numVacSalary.Value, cmbVacSchedule.Text);
            dgvVacancies.DataSource = list;
            if (list.Count == 0)
                MessageBox.Show("Совпадений не найдено.", "Результат поиска", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void FilterResumes()
        {
            var list = Database.SearchResumes(txtResPos.Text, cmbResEdu.Text, (int)numResExp.Value, txtResSkill.Text);
            dgvResumes.DataSource = list;
            if (list.Count == 0)
                MessageBox.Show("Совпадений не найдено.", "Результат поиска", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void MatchCandidates()
        {
            if (dgvVacancies.CurrentRow?.DataBoundItem is not Vacancy vac)
            {
                MessageBox.Show("Выберите вакансию в таблице!", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var matched = Database.MatchCandidatesForVacancy(vac);
            if (matched.Count == 0)
            {
                MessageBox.Show($"Подходящих кандидатов на вакансию «{vac.Position}» не найдено.", "Результат подбора", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            tabControl.SelectedIndex = 1;
            dgvResumes.DataSource = matched;
            MessageBox.Show($"Найдено подходящих кандидатов: {matched.Count}", "Подбор завершён", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void EditSelectedVacancy()
        {
            if (dgvVacancies.CurrentRow?.DataBoundItem is Vacancy vac)
            {
                using var f = new VacancyForm(vac);
                if (f.ShowDialog() == DialogResult.OK) LoadAllData();
            }
            else
            {
                MessageBox.Show("Выберите вакансию для редактирования!", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void EditSelectedResume()
        {
            if (dgvResumes.CurrentRow?.DataBoundItem is Resume res)
            {
                using var f = new ResumeForm(res);
                if (f.ShowDialog() == DialogResult.OK) LoadAllData();
            }
            else
            {
                MessageBox.Show("Выберите резюме для редактирования!", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void DeleteSelectedVacancy()
        {
            if (dgvVacancies.CurrentRow?.DataBoundItem is Vacancy vac)
            {
                if (MessageBox.Show($"Удалить вакансию «{vac.Position}»?", "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    Database.DeleteVacancy(vac.Id);
                    LoadAllData();
                }
            }
        }

        private void DeleteSelectedResume()
        {
            if (dgvResumes.CurrentRow?.DataBoundItem is Resume res)
            {
                if (MessageBox.Show($"Удалить резюме соискателя «{res.FullName}»?", "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    Database.DeleteResume(res.Id);
                    LoadAllData();
                }
            }
        }

        private void ShowVacancyDetails()
        {
            if (dgvVacancies.CurrentRow?.DataBoundItem is not Vacancy v) return;
            string info =
                $"ДОЛЖНОСТЬ: {v.Position}\r\n" +
                $"РАБОТОДАТЕЛЬ: {v.CompanyName}\r\n" +
                $"ЗАРАБОТНАЯ ПЛАТА: {v.Salary:N0} руб.\r\n" +
                $"ГРАФИК РАБОТЫ: {v.Schedule}\r\n" +
                $"ТРЕБУЕМЫЙ ОПЫТ: {v.RequiredExperience} лет\r\n" +
                $"ОБРАЗОВАНИЕ: {v.Education}\r\n\r\n" +
                $"ТРЕБОВАНИЯ К КАНДИДАТУ:\r\n{v.Requirements}\r\n\r\n" +
                $"КОНТАКТЫ РАБОТОДАТЕЛЯ:\r\n{v.ContactInfo}";
            using var dlg = new DetailsForm($"Карточка вакансии — {v.Position}", info);
            dlg.ShowDialog();
        }

        private void ShowResumeDetails()
        {
            if (dgvResumes.CurrentRow?.DataBoundItem is not Resume r) return;
            string info =
                $"СОИСКАТЕЛЬ: {r.FullName} (Возраст: {r.Age} лет)\r\n" +
                $"ЖЕЛАЕМАЯ ДОЛЖНОСТЬ: {r.DesiredPosition}\r\n" +
                $"ОЖИДАЕМАЯ ЗАРПЛАТА: {r.DesiredSalary:N0} руб.\r\n" +
                $"ОПЫТ РАБОТЫ: {r.WorkExperience} лет\r\n" +
                $"ОБРАЗОВАНИЕ: {r.Education} ({r.Specialty})\r\n\r\n" +
                $"ПРОФЕССИОНАЛЬНЫЕ НАВЫКИ:\r\n{r.Skills}\r\n\r\n" +
                $"КОНТАКТЫ СОИСКАТЕЛЯ:\r\n{r.ContactInfo}";
            using var dlg = new DetailsForm($"Карточка резюме — {r.FullName}", info);
            dlg.ShowDialog();
        }
    }
}