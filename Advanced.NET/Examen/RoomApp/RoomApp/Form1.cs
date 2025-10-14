using RoomApp.Models;

namespace RoomApp
{
    public partial class Form1 : Form
    {
        private ReservationCollection<Reservation> _reservations;

        public Form1()
        {
            InitializeComponent();
            _reservations = new ReservationCollection<Reservation>();
            InitializeComboboxes();
        }

        private void InitializeComboboxes()
        {
            cbbClients.DataSource = _reservations.Clients;
            cbbClients.DisplayMember = "Fullname";
            cbbClients.ValueMember = "ID";
            cbbRooms.DataSource = _reservations.Rooms;
            cbbRooms.DisplayMember = "Name";
            cbbRooms.ValueMember = "ID";
        }

        private void btnAddReservation_Click(object sender, EventArgs e)
        {
            try
            {
                _reservations.AddReservation(new Reservation()
                {
                    ClientID = (int)cbbClients.SelectedValue,
                    RoomID = (int)cbbRooms.SelectedValue,
                    Start = dtpStart.Value,
                    End = dtpEnd.Value,
                    Comment = txtComment.Text
                });
                txtResult.Text = "Reservation added.";
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Reservation error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAddNewReservation_Click(object sender, EventArgs e)
        {
            try
            {
                _reservations.AddNewReservation(
                    0, // ID parameter required by the method signature
                    (int)cbbRooms.SelectedValue,
                    (int)cbbClients.SelectedValue,
                    dtpStart.Value,
                    dtpEnd.Value,
                    txtComment.Text
                );
                txtResult.Text = "Reservation added.";
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Reservation error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SetResult(IEnumerable<string> strings)
        {
            if (strings != null)
            {
                txtResult.Text = "";
                foreach (string s in strings)
                {
                    txtResult.Text += s + Environment.NewLine;
                }
            }
        }

        private void btnQuery1_Click(object sender, EventArgs e)
        {
            SetResult(_reservations.GetReservationsForToday());
        }

        private void btnQuery2_Click(object sender, EventArgs e)
        {
            SetResult(_reservations.GetReservationCountPerRoom());
        }

        private void btnQuery3_Click(object sender, EventArgs e)
        {
            SetResult(_reservations.GetClientsStartingWithLetterA());
        }

        private void btnQuery4_Click(object sender, EventArgs e)
        {
            SetResult(_reservations.GetExpensiveRooms());
        }

        private void btnQuery5_Click(object sender, EventArgs e)
        {
            SetResult(_reservations.GetReservationCosts());
        }

        private void btnExport_Click(object sender, EventArgs e)
        {
            ExportRooms();
        }

        private void ExportRooms()
        {
            string exportLocation = "C:/temp/export.csv";

            Directory.CreateDirectory("C:/temp");

            if (File.Exists(exportLocation))
            {
                File.Delete(exportLocation);
            }

            string content = "";

            foreach (var room in _reservations.Rooms)
            {
                content += room.Name + "," + room.Location + "," + room.PricePerHour + Environment.NewLine;
            }

            File.WriteAllText(exportLocation, content);

            txtResult.Text = _reservations.Rooms.Count + " rooms were exported to: " + exportLocation;
        }
    }
}
