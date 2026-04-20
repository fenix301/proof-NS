import time

def convertir_celsius_a_farenheit(celsius):
    return (celsius * 9/5) + 32

print("--- Iniciando Monitoreo Térmico en Servidor HP ---")

try:
    while True:
        # Aquí simulamos la lectura de un sensor
        temp_c = 45 
        temp_f = convertir_celsius_a_farenheit(temp_c)
        
        print(f"Temperatura actual: {temp_c}°C ({temp_f}°F) - Todo normal.")
        time.sleep(10) # Espera 10 segundos
except KeyboardInterrupt:
    print("\nMonitoreo detenido por el usuario.")