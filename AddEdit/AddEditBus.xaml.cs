<Window x:Class="Businfo.AddEdit.AddEditBus"
        xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
        Title="Add / Edit Bus" Height="720" Width="1050" WindowStartupLocation="CenterScreen">
    <ScrollViewer VerticalScrollBarVisibility="Auto" Padding="16">
        <StackPanel>
            <!-- Top Bus Details -->
            <Border BorderBrush="#E5E7EB" BorderThickness="1" CornerRadius="6" Padding="14" Margin="0,0,0,14" Background="White">
                <StackPanel>
                    <Grid Margin="0,0,0,10">
                        <Grid.ColumnDefinitions>
                            <ColumnDefinition Width="*"/>
                            <ColumnDefinition Width="12"/>
                            <ColumnDefinition Width="*"/>
                            <ColumnDefinition Width="12"/>
                            <ColumnDefinition Width="*"/>
                        </Grid.ColumnDefinitions>

                        <StackPanel Grid.Column="0">
                            <TextBlock Text="LINE" FontWeight="SemiBold" Margin="0,0,0,4"/>
                            <ComboBox x:Name="LineCombo" SelectedIndex="0" Height="32">
                                <ComboBoxItem Content="ROADWAYS"/>
                                <ComboBoxItem Content="PRIVATE"/>
                            </ComboBox>
                        </StackPanel>

                        <StackPanel Grid.Column="2">
                            <TextBlock Text="From" FontWeight="SemiBold" Margin="0,0,0,4"/>
                            <ComboBox x:Name="FromCityCombo" ItemsSource="{Binding Stations}" IsEditable="True" Height="32"/>
                        </StackPanel>

                        <StackPanel Grid.Column="4">
                            <TextBlock Text="To" FontWeight="SemiBold" Margin="0,0,0,4"/>
                            <ComboBox x:Name="ToCityCombo" ItemsSource="{Binding Stations}" IsEditable="True" Height="32"/>
                        </StackPanel>
                    </Grid>

                    <StackPanel Margin="0,0,0,10">
                        <TextBlock Text="Route" FontWeight="SemiBold" Margin="0,0,0,4"/>
                        <TextBox x:Name="RouteTextBox" Height="32" VerticalContentAlignment="Center"/>
                    </StackPanel>

                    <Grid>
                        <Grid.ColumnDefinitions>
                            <ColumnDefinition Width="*"/>
                            <ColumnDefinition Width="12"/>
                            <ColumnDefinition Width="*"/>
                            <ColumnDefinition Width="12"/>
                            <ColumnDefinition Width="*"/>
                        </Grid.ColumnDefinitions>

                        <StackPanel Grid.Column="0">
                            <TextBlock Text="Name of Depo" FontWeight="SemiBold" Margin="0,0,0,4"/>
                            <TextBox x:Name="DepotTextBox" Height="32" VerticalContentAlignment="Center"/>
                        </StackPanel>

                        <StackPanel Grid.Column="2">
                            <TextBlock Text="Vendor" FontWeight="SemiBold" Margin="0,0,0,4"/>
                            <ComboBox x:Name="VendorCombo" SelectedIndex="0" Height="32">
                                <ComboBoxItem Content="RSRTC"/>
                                <ComboBoxItem Content="OTHER"/>
                            </ComboBox>
                        </StackPanel>

                        <StackPanel Grid.Column="4">
                            <TextBlock Text="Bus Type" FontWeight="SemiBold" Margin="0,0,0,4"/>
                            <ComboBox x:Name="BusTypeCombo" SelectedIndex="0" Height="32">
                                <ComboBoxItem Content="None"/>
                                <ComboBoxItem Content="Express"/>
                                <ComboBoxItem Content="Deluxe"/>
                                <ComboBoxItem Content="AC Sleeper"/>
                            </ComboBox>
                        </StackPanel>
                    </Grid>
                </StackPanel>
            </Border>

            <!-- Action Buttons: Reverse Route + Add Stop -->
            <StackPanel Orientation="Horizontal" Margin="0,0,0,10">
                <Button Content="Reverse Route &amp; Recalculate KM (0 se)"
                        Click="ReverseRoute_Click"
                        Padding="14,7"
                        Margin="0,0,10,0"
                        Background="#2563EB"
                        Foreground="White"
                        FontWeight="SemiBold"
                        BorderThickness="0"/>

                <Button Content="+ Add Stop at End"
                        Click="AddStopAtEnd_Click"
                        Padding="14,7"
                        Background="#10B981"
                        Foreground="White"
                        FontWeight="SemiBold"
                        BorderThickness="0"/>
            </StackPanel>

            <!-- Direct Row/Column Stops Table (No Popup) -->
            <DataGrid x:Name="StopsGrid"
                      ItemsSource="{Binding BusStops}"
                      AutoGenerateColumns="False"
                      CanUserAddRows="False"
                      HeadersVisibility="Column"
                      GridLinesVisibility="Horizontal"
                      RowHeight="42"
                      FontSize="13"
                      Background="White">
                <DataGrid.Columns>
                    <DataGridTemplateColumn Header="Station" Width="2*">
                        <DataGridTemplateColumn.CellTemplate>
                            <DataTemplate>
                                <ComboBox ItemsSource="{Binding DataContext.Stations, RelativeSource={RelativeSource AncestorType=DataGrid}}"
                                          SelectedItem="{Binding StationName, UpdateSourceTrigger=PropertyChanged}"
                                          IsEditable="True"
                                          VerticalContentAlignment="Center"
                                          Margin="4,2"/>
                            </DataTemplate>
                        </DataGridTemplateColumn.CellTemplate>
                    </DataGridTemplateColumn>

                    <DataGridTextColumn Header="Arrival"
                                        Binding="{Binding Arrival, UpdateSourceTrigger=PropertyChanged}"
                                        Width="*"/>

                    <DataGridTextColumn Header="Departure"
                                        Binding="{Binding Departure, UpdateSourceTrigger=PropertyChanged}"
                                        Width="*"/>

                    <DataGridTextColumn Header="Distance (KM)"
                                        Binding="{Binding DistanceKm, UpdateSourceTrigger=PropertyChanged}"
                                        Width="*"/>

                    <DataGridTemplateColumn Header="Day" Width="*">
                        <DataGridTemplateColumn.CellTemplate>
                            <DataTemplate>
                                <ComboBox SelectedValue="{Binding Day, UpdateSourceTrigger=PropertyChanged}"
                                          SelectedValuePath="Content"
                                          VerticalContentAlignment="Center"
                                          Margin="4,2">
                                    <ComboBoxItem Content="Day 1"/>
                                    <ComboBoxItem Content="Day 2"/>
                                    <ComboBoxItem Content="Day 3"/>
                                </ComboBox>
                            </DataTemplate>
                        </DataGridTemplateColumn.CellTemplate>
                    </DataGridTemplateColumn>

                    <DataGridTemplateColumn Header="Insert" Width="105">
                        <DataGridTemplateColumn.CellTemplate>
                            <DataTemplate>
                                <Button Content="Add Row"
                                        Click="InsertRowBelow_Click"
                                        Tag="{Binding}"
                                        Background="#34D399"
                                        Foreground="White"
                                        FontWeight="SemiBold"
                                        BorderThickness="0"
                                        Margin="4,4"/>
                            </DataTemplate>
                        </DataGridTemplateColumn.CellTemplate>
                    </DataGridTemplateColumn>

                    <DataGridTemplateColumn Header="Remove" Width="115">
                        <DataGridTemplateColumn.CellTemplate>
                            <DataTemplate>
                                <Button Content="Remove Row"
                                        Click="RemoveRow_Click"
                                        Tag="{Binding}"
                                        Background="#F87171"
                                        Foreground="White"
                                        FontWeight="SemiBold"
                                        BorderThickness="0"
                                        Margin="4,4"/>
                            </DataTemplate>
                        </DataGridTemplateColumn.CellTemplate>
                    </DataGridTemplateColumn>
                </DataGrid.Columns>
            </DataGrid>

            <!-- Bottom Save / Discard Buttons -->
            <StackPanel Orientation="Horizontal" Margin="0,14,0,0">
                <Button Content="Save and Post"
                        Click="SaveAndPost_Click"
                        Padding="18,8"
                        Margin="0,0,10,0"
                        Background="#34D399"
                        Foreground="White"
                        FontWeight="SemiBold"
                        BorderThickness="0"/>

                <Button Content="Discard"
                        Click="Discard_Click"
                        Padding="18,8"
                        Background="#F87171"
                        Foreground="White"
                        FontWeight="SemiBold"
                        BorderThickness="0"/>
            </StackPanel>
        </StackPanel>
    </ScrollViewer>
</Window>
