import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { environment } from '../../../environments/environment';
import { SingedImageUploadParams } from '../types/images.types';

@Injectable({
  providedIn: 'root'
})
export class ImagesApiService {
  private readonly http = inject(HttpClient);

  private readonly baseUrl = environment.apiUrl + '/api/images';

  signedParams(folder: string = '') {
    return this.http.get<SingedImageUploadParams>(`${this.baseUrl}/signed-params`, { params: { folder } });
  }

  uploadImage(params: SingedImageUploadParams, file: File, folder: string = '') {
    let form = new FormData()
    form.append('api_key', params.apiKey);
    form.append('signature', params.signature);
    form.append('timestamp', params.timestamp.toString());
    form.append('folder', folder);
    form.append('file', file);


    return this.http.post(`https://api.cloudinary.com/v1_1/${params.cloudName}/auto/upload`, form);
  }
}
