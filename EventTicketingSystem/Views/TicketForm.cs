using EventTicketingSystem.Controllers;
using EventTicketingSystem.Models;
using System;
using System.Windows.Forms;

namespace EventTicketingSystem.Views
{
    public partial class TicketForm : Form
    {
        // FIX for CS8618: The compiler needs to know these will be initialized.
        private readonly TicketController _ticketController;
        private readonly EventController _eventController;

        // Constructor for the Visual Studio Designer
        public TicketForm()
        {
            InitializeComponent();
            // FIX: Initialize controllers here to satisfy the compiler for the designer.
            _ticketController = new TicketController();
            _eventController = new EventController();
        }

        // Constructor for our application's logic
        public TicketForm(TicketController ticketController, EventController eventController) : this()
        {
            _ticketController = ticketController;
            _eventController = eventController;
        }

        private void TicketForm_Load(object sender, EventArgs e)
        {
            LoadEvents();
        }

        private void LoadEvents()
        {
            cmbEvent.DataSource = _eventController.GetAllEvents();
            cmbEvent.DisplayMember = "Name";
            cmbEvent.ValueMember = "EventId";
        }

        private void RefreshTicketGrid()
        {
            if (cmbEvent.SelectedItem is Event selectedEvent)
            {
                dataGridViewTickets.DataSource = _ticketController.GetTicketsForEvent(selectedEvent.EventId);
            }
        }

        private void cmbEvent_SelectedIndexChanged(object sender, EventArgs e)
        {
            RefreshTicketGrid();
        }

        private void btnAddTicket_Click(object sender, EventArgs e)
        {
            if (cmbEvent.SelectedItem is Event selectedEvent && decimal.TryParse(txtPrice.Text, out decimal price))
            {
                _ticketController.CreateTicketType(selectedEvent.EventId, txtTicketType.Text, price);
                RefreshTicketGrid();
            }
        }
    }
}