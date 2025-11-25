using FluentValidation.Results;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace FluentValidationExample
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        /// <summary>Handles the click event of the btnSaveCust contra
        /// 
        /// </summary>
        /// <param name="sender"> The  source of  the event.</param>
        /// <param name="e">The<see cref="EventArgs"/> instance  control </param>
        private void btnSaveCust_Click(object sender, EventArgs e)
        {
            customerBindingSource.EndEdit();
            Customer customer = customerBindingSource.Current as Customer;
            if (customer != null)
            {
                CustomerValidator validator = new CustomerValidator();
                ValidationResult results = validator.Validate(customer);

                if (results.IsValid)
                {
                  MessageBox.Show(" Validos .", "Mensaje", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    foreach (ValidationFailure failure in results.Errors)
                    {
                        MessageBox.Show(failure.ErrorMessage, "Mensaje", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                    MessageBox.Show(" inválidos.", "Mensaje", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }


        
        /// <summary>Handles the click event of the btnSaveCust contra
        /// 
        /// </summary>
        /// <param name="sender"> The  source of  the event.</param>
        /// <param name="e">The<see cref="EventArgs"/> instance  control </param>

        private void Form1_Load(object sender, EventArgs e)
        {
            customerBindingSource.DataSource = new Customer();
        }


    }
}
