using Gymcim.Business.Abstract;
using Gymcim.Business.DependencyResolvers.Ninject;
using Gymcim.DataAccess.ValidationRules.FluentValidation;
using Gymcim.Entities.Concrete;
using Gymcim.FormUI.Utilities;
using Pendo.Desktop;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace Gymcim.FormUI.Views.Schedules
{
    public partial class frmAddSchedule : MetroFramework.Forms.MetroForm
    {
        private Schedule schedule = new Schedule();
        private IScheduleService scheduleService;
        public frmAddSchedule()
        {
            InitializeComponent();
            scheduleService = InstanceFactory.GetInstance<IScheduleService>();
        }

        private void frmAddSchedule_Load(object sender, EventArgs e)
        {
            

        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            schedule.ScheduleName = tbxName.Text.Trim();
            schedule.ScheduleDesc = rTbxDesc.Text.Trim();
            try
            {
                ValidationTool.Validate(new ScheduleValidator(), schedule);
                scheduleService.Add(schedule, Session.currentUser);

                // Track a workout program saved after validation and the permission check pass.
                PendoSdk.Track("workout_program_created", new Dictionary<string, object>
                {
                    { "schedule_id", schedule.ScheduleID },
                    { "has_description", !string.IsNullOrEmpty(schedule.ScheduleDesc) }
                });

                MessageBox.Show("Çalışma Programı başarıyla oluşturuldu.", "Başarılı!");
                this.Close();

            } catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Hata!");
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
